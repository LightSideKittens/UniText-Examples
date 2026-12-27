from pathlib import Path
import re

root = Path(__file__).resolve().parent
assets = root / 'Assets' / 'UniTextExamples'
ids = {}
for meta in assets.rglob('*.meta'):
    guid = re.search(r'^guid: ([a-f0-9]{32})', meta.read_text(), re.M)[1]
    assert guid not in ids and meta.with_suffix('').exists(), meta
    ids[guid] = meta.with_suffix('')

for asset in assets.rglob('*'):
    if asset.suffix != '.meta':
        assert asset in ids.values(), asset

menu = (assets / 'Editor/ExamplesMenu.cs').read_text()
scenes = sorted(assets.glob('*.unity'))
assert len(scenes) == 13
extras = {
    'Formulas': {'mathFont': 'Math.bytes'},
    'VariableFont': {'variable': 'Outfit.bytes'},
    'MediaPaste': {'imageBytes': 'Still.bytes', 'videoBytes': 'Wave.bytes'},
}
for path in scenes:
    name = path.stem
    scene = path.read_text(encoding='utf-8')
    assert next(g for g, file in ids.items() if file == path) in menu, name
    fields = dict(wordmark='Brand.png', regular='Regular.bytes', bold='Bold.bytes', m_Script=name+'.cs')
    for key, expected in {**fields, **extras.get(name, {})}.items():
        guid = re.search(key + r': .*?guid: ([a-f0-9]{32})', scene)[1]
        assert ids[guid].name == expected, (name, key)
    print(name, 'OK')

# A single attractive frame cannot demonstrate timing or state changes.
def frame_count(path):
    data = path.read_bytes()
    assert data[:4] == b'RIFF' and data[8:12] == b'WEBP', path
    cursor = 12
    count = 0
    while cursor + 8 <= len(data):
        chunk = data[cursor:cursor + 4]
        size = int.from_bytes(data[cursor + 4:cursor + 8], 'little')
        count += chunk == b'ANMF'
        cursor += 8 + size + size % 2
    assert cursor == len(data), path
    return count

readme = (root / 'README.md').read_text(encoding='utf-8')
for scene in (path.stem for path in scenes):
    clip = 'Previews/' + scene + '.webp'
    assert clip in readme and frame_count(root / clip) > 2, scene
    assert (root / 'Previews' / (scene+'-scene.webp')).is_file()
    assert ('Assets/UniTextExamples/'+scene+'.cs') in readme
for link in re.findall(r'\]\(([^)]+)\)', readme):
    if not link.startswith(('https://', '#')):
        assert (root / link).is_file(), link
print('Animated previews and local README links OK')
