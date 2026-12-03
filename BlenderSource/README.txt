FUENTE DE LOS MODELOS BLENDER

- MiniBR_Original_Assets.blend: archivo editable de Blender con el combatiente y el árbol originales.
- generate_assets.py: generador usado para producir las mallas y exportarlas como FBX a Assets/Models/Resources.
- Los FBX importados por Unity son BR_Fighter.fbx y BR_Tree.fbx.
- En el ZIP del proyecto se incluyen completos el .blend y los FBX. En el repositorio privado, el .blend y el FBX del combatiente están divididos en archivos .part para respetar el límite de carga; BuildScript.Android los reconstruye automáticamente antes de compilar.
- Si clonas el repositorio y necesitas editar los archivos en Blender, ejecuta `python3 BlenderSource/assemble_asset_parts.py` para reconstruir las partes.

Las mallas son originales, low-poly y estáticas (no incluyen animaciones ni esqueleto). El generador se ejecutó y se probaron los FBX al importarlos de vuelta en Blender: se detectaron 5 mallas/materiales para el combatiente (1,842 vértices en total) y 3 mallas/materiales para el árbol (200 vértices), con alturas aproximadas de 1.97 m y 5.85 m.

Para regenerar, abre el archivo en Blender y ejecuta generate_assets.py desde la carpeta del proyecto. Fue probado con Blender 2.79 en modo de fondo; el .blend se conserva editable y las exportaciones FBX son los archivos que consume Unity.
