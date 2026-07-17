using UnityEngine;

namespace MinexXR
{
    /// <summary>
    /// Fábrica de primitivas coloreadas. Centraliza el patrón de crear una
    /// primitiva de Unity y asignar el color de su material.
    /// </summary>
    public static class PrimitiveFactory
    {
        /// <summary>
        /// Crea una primitiva del tipo indicado y le asigna el color de material.
        /// </summary>
        public static GameObject CreateColored(PrimitiveType type, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.GetComponent<Renderer>().material.color = color;
            return go;
        }
    }
}
