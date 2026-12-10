using UnityEngine;
using Utilities;

namespace Stealth
{
    public interface IDetectionStrategy
    {
        bool Excecute(Transform player, Transform detector, CountdownTimer timer);
    }
}