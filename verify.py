from pathlib import Path
import re

root = Path(__file__).resolve().parent
assets = root / 'Assets' / 'UniTextExamples'
ids = {}
for meta in assets.rglob('*.meta'):
    guid = re.search(r'^guid: ([a-f0-9]{32})', meta.read_text(), re.M)[1]
    assert guid not in ids and meta.with_suffix('').exists(), meta
    ids[guid] = meta.with_suffix('')

for name in ['TextAnimation', 'Composition', 'CustomTags']:
    scene = (assets / (name + '.unity')).read_text()
    for key, expected in [('artwork', name+'.png'), ('regular', 'Regular.bytes'),
                          ('bold', 'Bold.bytes'), ('m_Script', name+'.cs')]:
        guid = re.search(key + r': .*?guid: ([a-f0-9]{32})', scene)[1]
        assert ids[guid].name == expected, (name, key)
    assert (root / 'Previews' / (name+'.webp')).is_file()
    print(name, 'OK')
