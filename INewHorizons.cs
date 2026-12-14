using OWML.Common;
using UnityEngine;
using UnityEngine.Events;

namespace CoderKearns.OuterWildsScrapyard
{
    public interface INewHorizons
    {
        void LoadConfigs(IModBehaviour mod);
        GameObject GetPlanet(string name);
        UnityEvent<string> GetBodyLoadedEvent();
    }
}
