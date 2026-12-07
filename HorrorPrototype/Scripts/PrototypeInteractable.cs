using UnityEngine;
namespace HorrorPrototype
{
    // Keep this component on the logic root when replacing its Visual child.
    public abstract class PrototypeInteractable : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public abstract void Interact();
    }
}
