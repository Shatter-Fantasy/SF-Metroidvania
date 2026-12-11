using UnityEngine;

namespace SF.DialogueModule
{
    using SF.Characters.Controllers;
    using SF.Interactables;
    /// <summary>
    /// Activates a dialogue conversation from an interaction and lets all connected clients
    /// know if a player is in a conversation  and related information about the conversation.
    /// </summary>
    public class DialogueActivator : MonoBehaviour, IInteractable<PlayerController>
    {
        [field:SerializeField] public InteractableMode InteractableMode { get; set; }

        [SerializeField] private DialogueConversation _dialogueConversation;
        
        public void Interact()
        {
            // Pureposely left empty for now.
        }
        
        public void Interact(PlayerController interactingComponent)
        {
            if(_dialogueConversation != null)
                DialogueManager.TriggerConversation(_dialogueConversation,this);
        }

        public void Interact<T>(in T interactingObj) where T : class
        {
         
        }
    }
}
