using UnityEngine;

namespace Stealth
{
    public interface IState
    {

        void OnEnter();

        void Update();

        void FixedUpdate();

        void OnExit();
    }

}

