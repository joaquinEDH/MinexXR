using System.Collections.Generic;
using UnityEngine;

namespace MinexXR
{
    /// <summary>
    /// Construye la maqueta preliminar de la bomba Parker Denison Gold Cup P14
    /// a partir de primitivas. NO es un modelo definitivo: sirve como marcador
    /// de posición mientras el cliente entrega material técnico (CAD, manuales).
    /// Eje principal de la bomba: eje Z (el eje de transmisión sale hacia -Z).
    /// </summary>
    public static class PumpModelBuilder
    {
        static readonly Color Steel        = new Color(0.78f, 0.80f, 0.83f);
        static readonly Color SteelDark    = new Color(0.55f, 0.58f, 0.62f);
        static readonly Color Graphite     = new Color(0.23f, 0.25f, 0.28f);
        static readonly Color GraphiteLight= new Color(0.32f, 0.35f, 0.40f);
        static readonly Color Bronze       = new Color(0.79f, 0.63f, 0.33f);
        static readonly Color CopperDark   = new Color(0.66f, 0.44f, 0.25f);

        public static List<PumpPart> Build(Transform pumpRoot)
        {
            var parts = new List<PumpPart>
            {
                BuildShaft(pumpRoot),
                BuildHousing(pumpRoot),
                BuildBarrel(pumpRoot),
                BuildValvePlate(pumpRoot),
                BuildCover(pumpRoot)
            };
            return parts;
        }

        static PumpPart BuildShaft(Transform parent)
        {
            var root = NewPartRoot(parent, "Parte_Eje", new Vector3(0f, 0f, -0.75f));
            Piece(PrimitiveType.Cylinder, root, Vector3.zero, new Vector3(90, 0, 0), new Vector3(0.12f, 0.45f, 0.12f), Steel);
            Piece(PrimitiveType.Cylinder, root, new Vector3(0, 0, -0.42f), new Vector3(90, 0, 0), new Vector3(0.22f, 0.04f, 0.22f), SteelDark);

            return InitPart(root, "eje", "Eje de transmisión",
                "Transmite el par del motor hacia el barrilete portapistones, generando el movimiento rotatorio de bombeo.",
                "Eje estriado montado sobre rodamientos en la carcasa frontal. Su alineación y estado superficial son críticos para evitar vibración y desgaste prematuro del conjunto rotatorio.",
                new Vector3(0f, 0f, -1.7f));
        }

        static PumpPart BuildHousing(Transform parent)
        {
            var root = NewPartRoot(parent, "Parte_Carcasa", new Vector3(0f, 0f, -0.2f));
            Piece(PrimitiveType.Cylinder, root, Vector3.zero, new Vector3(90, 0, 0), new Vector3(0.68f, 0.35f, 0.68f), Graphite);
            Piece(PrimitiveType.Cylinder, root, new Vector3(0, 0, -0.4f), new Vector3(90, 0, 0), new Vector3(0.5f, 0.06f, 0.5f), GraphiteLight);
            Piece(PrimitiveType.Cube, root, new Vector3(-0.24f, -0.36f, 0f), Vector3.zero, new Vector3(0.14f, 0.12f, 0.5f), GraphiteLight);
            Piece(PrimitiveType.Cube, root, new Vector3(0.24f, -0.36f, 0f), Vector3.zero, new Vector3(0.14f, 0.12f, 0.5f), GraphiteLight);

            return InitPart(root, "carcasa", "Carcasa principal",
                "Aloja y protege los componentes internos, contiene el fluido hidráulico y proporciona los puntos de montaje de la bomba.",
                "Cuerpo principal de fundición. Incorpora las cavidades internas por donde circula el aceite y el drenaje de carcasa. En una inspección básica no se retira: los demás componentes se extraen desde su parte trasera.",
                new Vector3(0f, 0f, -0.5f));
        }

        static PumpPart BuildBarrel(Transform parent)
        {
            var root = NewPartRoot(parent, "Parte_Barrilete", new Vector3(0f, 0f, 0.35f));
            Piece(PrimitiveType.Cylinder, root, Vector3.zero, new Vector3(90, 0, 0), new Vector3(0.42f, 0.2f, 0.42f), Bronze);
            for (int i = 0; i < 5; i++)
            {
                float ang = i * Mathf.PI * 2f / 5f;
                var pos = new Vector3(Mathf.Cos(ang) * 0.13f, Mathf.Sin(ang) * 0.13f, -0.26f);
                Piece(PrimitiveType.Cylinder, root, pos, new Vector3(90, 0, 0), new Vector3(0.07f, 0.08f, 0.07f), Steel);
            }

            return InitPart(root, "barrilete", "Barrilete portapistones",
                "Contiene los pistones axiales que aspiran e impulsan el fluido hidráulico al girar solidario al eje.",
                "Bloque cilíndrico con alojamientos para los pistones (representados de forma simplificada en esta maqueta). Gira apoyado contra la placa de válvulas; el sello entre ambos define la eficiencia volumétrica de la bomba.",
                new Vector3(0f, 0f, 0.85f));
        }

        static PumpPart BuildValvePlate(Transform parent)
        {
            var root = NewPartRoot(parent, "Parte_PlacaValvulas", new Vector3(0f, 0f, 0.62f));
            Piece(PrimitiveType.Cylinder, root, Vector3.zero, new Vector3(90, 0, 0), new Vector3(0.46f, 0.03f, 0.46f), CopperDark);

            return InitPart(root, "placa", "Placa de válvulas",
                "Distribuye el fluido: conecta alternadamente cada pistón con la lumbrera de aspiración y la de impulsión.",
                "Placa con lumbreras en forma de riñón (kidney ports). Su superficie lapeada sella contra el barrilete. Rayaduras o erosión en esta pieza son una causa típica de pérdida de caudal.",
                new Vector3(0f, 0f, 1.45f));
        }

        static PumpPart BuildCover(Transform parent)
        {
            var root = NewPartRoot(parent, "Parte_TapaTrasera", new Vector3(0f, 0f, 0.78f));
            Piece(PrimitiveType.Cylinder, root, Vector3.zero, new Vector3(90, 0, 0), new Vector3(0.68f, 0.09f, 0.68f), GraphiteLight);
            Piece(PrimitiveType.Cylinder, root, new Vector3(0f, 0.36f, 0f), Vector3.zero, new Vector3(0.16f, 0.1f, 0.16f), Graphite);
            Piece(PrimitiveType.Cylinder, root, new Vector3(0.36f, 0f, 0f), new Vector3(0, 0, 90), new Vector3(0.13f, 0.09f, 0.13f), Graphite);

            return InitPart(root, "tapa", "Tapa trasera (cubierta de puertos)",
                "Cierra el conjunto, aloja las conexiones hidráulicas de aspiración e impulsión y respalda la placa de válvulas.",
                "Cubierta apernada a la carcasa. Al retirarla se accede a la placa de válvulas y al barrilete para inspección. Según configuración, aloja además válvulas de control.",
                new Vector3(0f, 0f, 2.1f));
        }

        // ----- helpers -----

        static Transform NewPartRoot(Transform parent, string name, Vector3 assembledLocalPos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = assembledLocalPos;
            return go.transform;
        }

        static PumpPart InitPart(Transform root, string id, string name, string func, string desc, Vector3 explodedPos)
        {
            var part = root.gameObject.AddComponent<PumpPart>();
            part.Init(id, name, func, desc, explodedPos);
            return part;
        }

        static GameObject Piece(PrimitiveType type, Transform parent, Vector3 localPos, Vector3 localEuler, Vector3 localScale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;
            var r = go.GetComponent<Renderer>();
            r.material.color = color;
            return go;
        }
    }
}
