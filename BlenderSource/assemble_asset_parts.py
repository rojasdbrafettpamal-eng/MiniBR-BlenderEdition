from pathlib import Path
import gzip

root = Path(__file__).resolve().parent.parent
source = root / 'BlenderSource'
items = {
    'MiniBR_Original_Assets.blend': source / 'MiniBR_Original_Assets.blend',
    'BR_Fighter.fbx': root / 'Assets/Models/Resources/Fighters/BR_Fighter.fbx',
}
for filename, target in items.items():
    parts = sorted(source.glob(filename + '.part*'))
    if parts:
        target.parent.mkdir(parents=True, exist_ok=True)
        with target.open('wb') as output:
            for part in parts:
                output.write(part.read_bytes())
        if filename.endswith('.blend'):
            data = target.read_bytes()
            valid = gzip.decompress(data).startswith(b'BLENDER') if data.startswith(b'\x1f\x8b') else data.startswith(b'BLENDER')
            if not valid:
                target.unlink()
                raise SystemExit('Las partes del archivo Blender no forman un .blend válido.')
        print('Reconstruido:', target.relative_to(root))
    elif not target.exists():
        raise SystemExit('Faltan partes y archivo completo para ' + filename)
print('Archivos fuente listos.')
