using OWML.Common;
using UnityEngine;
using UnityEngine.Events;

namespace CoderKearns.OuterWildsScrapyard
{
    public interface INewHorizons
    {
        void LoadConfigs(IModBehaviour mod);
        void CreatePlanet(string config, IModBehaviour mod);
        GameObject GetPlanet(string name);
        UnityEvent<string> GetBodyLoadedEvent();
    }
}
