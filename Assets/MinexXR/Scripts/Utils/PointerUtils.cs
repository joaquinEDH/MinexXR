using UnityEngine.EventSystems;

namespace MinexXR
{
    /// <summary>
    /// Utilidades relacionadas con el puntero y la interacción con la UI.
    /// </summary>
    public static class PointerUtils
    {
        /// <summary>
        /// Indica si el puntero está actualmente sobre un elemento de la UI (uGUI),
        /// para evitar que el clic/arrastre se propague a la escena 3D.
        /// </summary>
        public static bool IsPointerOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }
    }
}
