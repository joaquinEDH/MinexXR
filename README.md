# MINEX XR — Boceto funcional v0.1

Prototipo demostrable del **módulo de capacitación en realidad virtual para equipo mecánico minero**, según el [Documento de Alcance Inicial v0.1](Docs/MINEX_XR_Documento_de_Alcance_Inicial_v0.1.pdf).

> ⚠️ **Maqueta preliminar.** El modelo 3D de la bomba (Parker Denison Gold Cup P14) está construido con primitivas como marcador de posición y los contenidos técnicos son de demostración, **sujetos a validación por un experto**. Este boceto sirve para que el cliente valide el flujo y el alcance, no como producto final.

## Cómo ejecutarlo

1. Abrir el proyecto con **Unity 6.3 (6000.3.19f1)**.
2. En el menú superior de Unity: **MINEX XR → Abrir escena demo** (o abrir directamente `Assets/MinexXR/Scenes/MinexXR_Demo.unity`).
3. Presionar **Play**.

Si la escena diera problemas, usar **MINEX XR → Regenerar escena demo** (la crea de nuevo por código).

Toda la escena (cámara, luces, bomba, interfaz) se construye automáticamente en tiempo de ejecución desde `AppBootstrap`; no requiere assets externos.

## Qué incluye (mapeo con el documento de alcance)

| Flujo propuesto (sección 5 del documento) | Estado |
|---|---|
| Pantalla inicial con nombre del módulo | ✅ Menú principal |
| Selección del modo de capacitación | ✅ Capacitación guiada / Exploración libre |
| Instrucciones de controles y objetivo | ✅ Pantalla previa a cada modo |
| Equipo en estado ensamblado | ✅ Maqueta de 5 piezas |
| Vista explosionada reversible (CA-03) | ✅ Botón o tecla `E`, animada |
| Selección de piezas con nombre, función y descripción (CA-04) | ✅ Modo exploración libre |
| Secuencia guiada con pieza destacada por paso | ✅ 4 pasos de desmontaje para inspección |
| Validación de acción correcta/incorrecta (CA-05) | ✅ Con registro de errores |
| Retroalimentación visual, sonora y textual | ✅ Banner + tonos generados por código |
| Reiniciar y volver a ejecutar (CA-06) | ✅ Botón Reiniciar / Menú |
| Resumen final de la actividad | ✅ Pasos, errores y tiempo |

**Piezas incluidas (3–5 según alcance):** carcasa principal, eje de transmisión, barrilete portapistones, placa de válvulas y tapa trasera (cubierta de puertos).

## Controles (modalidad escritorio)

| Acción | Control |
|---|---|
| Rotar cámara | Arrastrar con el mouse |
| Zoom | Rueda del mouse |
| Seleccionar pieza | Clic izquierdo |
| Vista explosionada / ensamblada | Tecla `E` o botón en pantalla |

## Limitaciones conocidas

- **Modalidad escritorio (mouse y teclado).** El soporte VR queda pendiente hasta que el cliente confirme el visor objetivo (sección "Hardware" del documento). La arquitectura separa interacción de lógica para facilitar esa migración.
- Modelo 3D con primitivas: se reemplazará cuando exista CAD, manuales o material fotográfico del equipo confirmado.
- Nombres, funciones y secuencia de desmontaje son contenido preliminar **no validado técnicamente**.
- Sin persistencia de resultados ni registro de usuarios (excluido del MVP según sección 6).

## Estructura del código

```
Assets/MinexXR/
├── Scenes/MinexXR_Demo.unity      Escena mínima (solo el bootstrap)
├── Scripts/
│   ├── AppBootstrap.cs            Punto de entrada; construye escena y coordina modos
│   ├── PumpModelBuilder.cs        Maqueta preliminar de la bomba (5 piezas)
│   ├── PumpPart.cs                Pieza interactiva: datos, resaltado, animaciones
│   ├── ExplodedViewController.cs  Vista ensamblada ↔ explosionada
│   ├── GuidedSequenceController.cs Secuencia guiada, validación, errores y tiempo
│   ├── PartInteractionController.cs Hover y clic sobre piezas (raycast)
│   ├── OrbitCameraController.cs   Cámara orbital de escritorio
│   ├── TrainingUI.cs              Toda la interfaz (uGUI generada por código)
│   └── AudioFeedback.cs           Tonos de retroalimentación generados por código
└── Editor/MinexSceneBuilder.cs    Menú "MINEX XR" en el editor
```

## Próximos pasos (requieren respuesta del cliente)

Las preguntas de validación están en la sección 8 del documento de alcance. Lo crítico para evolucionar este boceto: confirmación del equipo, procedimiento a enseñar, material técnico (CAD/manuales), hardware VR objetivo y perfil del usuario final.
