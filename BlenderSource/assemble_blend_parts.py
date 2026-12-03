from pathlib import Path

folder = Path(__file__).resolve().parent
parts = sorted(folder.glob('MiniBR_Original_Assets.blend.part*'))
if not parts:
    raise SystemExit('No hay partes .blend en esta carpeta. El ZIP completo del proyecto ya incluye MiniBR_Original_Assets.blend.')
target = folder / 'MiniBR_Original_Assets.blend'
with target.open('wb') as output:
    for part in parts:
        output.write(part.read_bytes())
if not target.read_bytes().startswith(b'BLENDER'):
    target.unlink(missing_ok=True)
    raise SystemExit('Las partes no forman un archivo .blend válido.')
print('Archivo Blender reconstruido:', target)
