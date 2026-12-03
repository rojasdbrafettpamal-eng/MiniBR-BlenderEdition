MINI BATTLE ROYALE — BLENDER EDITION
Proyecto Unity independiente basado en el original MiniBR (Unity 2022.3.45f1).

QUÉ CAMBIÓ
- Conserva los controles, el menú, las seis apariencias, el mapa, la zona, las armas, el bot y las reglas de la versión original.
- Sustituye el aspecto visual de los combatientes por un modelo 3D original de superviviente y los árboles del escenario por un modelo 3D original de árbol.
- Las mallas se crearon en Blender. El archivo editable BlenderSource/MiniBR_Original_Assets.blend va completo en el ZIP del proyecto; los FBX que Unity importa están en Assets/Models/Resources/. En el repositorio, el flujo reconstruye automáticamente el .blend y el FBX del combatiente desde las partes almacenadas en GitHub.
- El código conserva los modelos de primitivas originales como alternativa de seguridad si un FBX no se importa.
- Es un modelo estático (sin animación/esqueleto); el combate y movimiento siguen el comportamiento original.

ABRIR
Abre esta carpeta completa como proyecto con Unity 2022.3.45f1. No muevas los FBX fuera de Assets/Models/Resources: el juego los carga desde Resources. En Android usa arquitectura ARM64 y orientación horizontal, configuradas por el script de compilación.

COMPILAR APK CON GITHUB ACTIONS
El flujo de trabajo está en .github/workflows/build.yml y se inicia desde Actions → Build Android APK → Run workflow. El APK, si el trabajo termina correctamente, se publica como artefacto MiniBR-BlenderEdition-apk.
GitHub necesita secretos válidos de Unity para iniciar el editor: UNITY_LICENSE, UNITY_EMAIL y UNITY_PASSWORD. No incluyas esos valores en los archivos del proyecto ni en mensajes públicos. La licencia debe ser una licencia autorizada de Unity; no se incluye ni se suplanta una licencia en esta entrega.

CONTROLES
Joystick izquierdo para moverse; arrastrar por la parte derecha para mirar; FUEGO, SALTAR y RECARGAR en los botones táctiles. En el editor de Unity/PC hay controles de teclado y ratón.

ORIGEN Y SEGURIDAD
Esta copia es separada. No modifica MiniBR ni su commit original bb37928414a28c9dad9c285c55370f255b965ce.