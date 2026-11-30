using System;
using System.Linq;
using UnityEngine;
using Zlipacket.Core.Tools.Attibute;

namespace Zlipacket.Core.UI.Canvas
{
    [RequireComponent(typeof(CanvasGroup))]
    public class PanelLayerManager : MonoBehaviour, ICgController
    {
        [SerializeField] private CanvasGroup cg;
        [SerializeField] private PanelLayer[] layers;
        
        public CanvasGroupController cgController { get; private set; }

        [InspectorButton(nameof(ToggleVisibility), 150)]
        public bool toggleVisibility;
        [InspectorButton(nameof(ToggleInteractable), 150)]
        public bool toggleInteractable;

        private void Awake()
        {
            cgController = new CanvasGroupController(this, cg);
        }

        public PanelLayer GetLayer(string layerName)
        {
            PanelLayer layer = layers.FirstOrDefault(l => string.Equals(l.layerName.ToLower(), layerName.ToLower(),
                StringComparison.InvariantCulture));
            if (layer == null)
            {
                Debug.LogError($"Canvas layer {layerName} not found.");
            }
            
            return layer;
        }
        
        public PanelLayer[] GetLayers() => layers;

        public void ShowAll(float speed = 1, bool immediate = false, Action callback = null)
        {
            foreach (var layer in layers)
                layer.Show(speed, immediate, callback);
        }

        public void HideAll(float speed = 1, bool immediate = false, Action callback = null)
        {
            foreach (var layer in layers)
                layer.Hide(speed, immediate, callback);
        }
        
        public void Show(float speed = 1, bool immediate = false, Action callback = null) => cgController.Show(speed, immediate, callback);
        public void Hide(float speed = 1, bool immediate = false, Action callback = null) => cgController.Hide(speed, immediate, callback);
        public void SetInteractableState(bool state) => cgController.SetInteractableState(state);

        public void ToggleVisibility()
            => cg.alpha = cg.alpha < 1 ? 1 : 0;
        public void ToggleInteractable()
            => cg.interactable = !cg.interactable;
    }
}