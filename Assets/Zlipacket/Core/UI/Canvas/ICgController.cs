using System;

namespace Zlipacket.Core.UI.Canvas
{
    public interface ICgController
    {
        public void Show(float speed = 1f, bool immediate = false, Action callback = null);
        public void Hide(float speed = 1f, bool immediate = false, Action callback = null);

        public void Show(bool immediate = false) => Show(1f, immediate: immediate);
        public void Hide(bool immediate = false) => Hide(1f, immediate: immediate);

        public void SetInteractableState(bool state);
    }
}