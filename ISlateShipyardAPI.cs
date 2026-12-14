using UnityEngine;

namespace CoderKearns.OuterWildsScrapyard
{
    public interface ISlateShipyardAPI
    {
        GameObject SpawnShipyard(Transform parent, Vector3 localPosition, Vector3 localRotation);
    }
}
