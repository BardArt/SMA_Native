from collections import Counter
from contextlib import ExitStack
from functools import lru_cache
from pathlib import Path
import os
import re
import struct
import subprocess
import sys
import sysconfig
from tempfile import NamedTemporaryFile, TemporaryDirectory


PACKAGES = ('UnityPy==1.25.4', 'PyYAML==6.0.3')
FORMATS = {
    'SInt8': 'b', 'UInt8': 'B', 'char': 'B',
    'short': 'h', 'SInt16': 'h', 'UInt16': 'H', 'unsigned short': 'H',
    'int': 'i', 'SInt32': 'i', 'UInt32': 'I', 'unsigned int': 'I', 'Type*': 'I',
    'long long': 'q', 'SInt64': 'q', 'UInt64': 'Q', 'unsigned long long': 'Q',
    'FileSize': 'Q', 'float': 'f', 'double': 'd', 'bool': '?',
}
SHADER_FIELDS = (
    'm_ParsedForm', 'platforms', 'offsets', 'compressedLengths',
    'decompressedLengths', 'compressedBlob', 'stageCounts', 'm_ShaderIsBaked',
)
TEXT_SHADERS = {'TextMeshPro/Distance Field', 'TextMeshPro/Mobile/Distance Field'}


def load_dependencies(cache):
    cache_tag = sys.implementation.cache_tag + '-' + sysconfig.get_platform()
    packages = cache / (cache_tag + '-' + '-'.join(PACKAGES).replace('==', '-'))
    if not packages.is_dir():
        with TemporaryDirectory(dir=cache) as temporary:
            staged = Path(temporary) / 'packages'
            subprocess.run([
                sys.executable, '-I', '-m', 'pip', 'install', '--disable-pip-version-check',
                '--no-input', '--prefer-binary', '--target', str(staged), *PACKAGES,
            ], check=True)
            try:
                staged.rename(packages)
            except FileExistsError:
                if not packages.is_dir():
                    raise
    sys.path.insert(0, str(packages))


@lru_cache(maxsize=24)
def read_shader(path):
    import yaml

    text = Path(path).read_text(encoding='utf-8-sig').split('\n', 3)[-1]
    text = re.sub(r'(?m)^(\s*- ):(?=\s)', r'\1"":', text)
    return next(iter(yaml.load(text, Loader=yaml.CBaseLoader).values()))


def convert(node, value):
    kind = node.m_Type
    children = node.m_Children
    if kind == 'string':
        return value or ''
    if kind == 'TypelessData':
        return bytes.fromhex(value or '')
    if kind == 'bool':
        return str(value).lower() in ('1', 'true')
    if kind in ('float', 'double'):
        return float(str(value or '0').replace('.inf', 'inf').replace('.nan', 'nan'))
    if kind in FORMATS:
        return int(value or 0)
    if kind == 'pair':
        if isinstance(value, dict):
            value = (value['first'], value['second']) if 'first' in value else next(iter(value.items()))
        return tuple(convert(child, item) for child, item in zip(children, value))
    if children and children[0].m_Type == 'Array':
        item_type = children[0].m_Children[1]
        if not value:
            return []
        if item_type.m_Type in FORMATS and isinstance(value, str):
            return [item[0] for item in struct.iter_unpack('<' + FORMATS[item_type.m_Type], bytes.fromhex(value))]
        if item_type.m_Type == 'pair' and isinstance(value, dict):
            value = list(value.items())
        return [convert(item_type, item) for item in value]
    fields = value or {}
    return {child.m_Name: convert(child, fields.get(child.m_Name)) for child in children}


def shader_name(tree):
    return tree['m_Name'] or tree.get('m_ParsedForm', {}).get('m_Name', '')


def native_text_shaders(objects):
    result = {}
    for obj in objects:
        if obj.type.name != 'Shader' or obj.byte_size > 1024**2:
            continue
        tree = obj.read_typetree()
        name = shader_name(tree)
        if name in TEXT_SHADERS and len(tree.get('compressedBlob', ())) > 32 and len(tree['platforms']) > 1:
            result[name] = tree
    return result


def restore(objects, sources):
    donors = None
    changed = {}
    counts = Counter()
    for location, (kind, source_path) in sources.items():
        obj = objects[location]
        if obj.type.name != kind:
            raise ValueError(f'Unexpected packed asset type for {location}: {obj.type.name}')
        tree = obj.read_typetree()
        compute = kind == 'ComputeShader'
        if (compute and tree['variants']) or (not compute and len(tree.get('compressedBlob', ())) > 32):
            continue

        name = shader_name(tree)
        if not compute and name in TEXT_SHADERS and donors is None:
            donors = native_text_shaders(objects.values())
        if not compute and donors is not None and name in donors:
            tree.update({field: donors[name][field] for field in SHADER_FIELDS if field in donors[name]})
        else:
            source = read_shader(source_path)
            if (compute and not source.get('variants')) or (not compute and len(source.get('compressedBlob') or '') <= 64):
                print(f'Skipped {kind} {name}: source has no compiled programs')
                continue
            if shader_name(source) != name:
                raise ValueError(f'Mismatched shader for {location}: {source_path} is not {name}')
            nodes = {node.m_Name: node for node in obj._get_typetree_node().m_Children}
            fields = ('variants',) if compute else SHADER_FIELDS
            for field in fields:
                if field in nodes and field in source:
                    tree[field] = convert(nodes[field], source[field])
        obj.save_typetree(tree)
        changed[location[0]] = obj.assets_file
        counts[kind] += 1
        print(f'Restored {kind} {name} in {location[0]}')
    return changed, counts


def patch_player(data_directory, sources):
    import UnityPy

    bundle_path = data_directory / 'data.unity3d'
    bundled = bundle_path.is_file()
    paths = [bundle_path] if bundled else sorted(
        set(data_directory.glob('*.assets')) | {data_directory / name for name, _ in sources}
    )
    pending = {}
    try:
        with ExitStack() as stack:
            environment = UnityPy.Environment(path=str(data_directory))
            for path in paths:
                environment.load_file(stack.enter_context(path.open('rb')), name=path.name)
            shaders = {
                (Path(obj.assets_file.name).name, obj.path_id): obj for obj in environment.objects
                if obj.type.name in ('Shader', 'ComputeShader')
            }
            changed, counts = restore(shaders, sources)
            outputs = {bundle_path: environment.files[bundle_path.name]} if bundled and changed else {
                data_directory / name: file for name, file in changed.items()
            }
            for path, file in outputs.items():
                with NamedTemporaryFile(dir=path.parent, prefix=path.name + '.', suffix='.tmp', delete=False) as output:
                    pending[path] = Path(output.name)
                    output.write(file.save(packer='original') if bundled else file.save())
        for path, temporary in pending.items():
            os.replace(temporary, path)
        print(f'SMA shader restoration: {counts["Shader"]} shaders, {counts["ComputeShader"]} compute shaders')
    finally:
        for temporary in pending.values():
            temporary.unlink(missing_ok=True)


if __name__ == '__main__':
    data_directory, manifest = map(Path, sys.argv[1:])
    load_dependencies(manifest.parent)
    sources = {}
    for line in manifest.read_text(encoding='utf-8-sig').splitlines():
        name, asset_id, kind, source_path = line.split('\t')
        sources[(Path(name).name, int(asset_id))] = (kind, source_path)
    patch_player(data_directory, sources)
