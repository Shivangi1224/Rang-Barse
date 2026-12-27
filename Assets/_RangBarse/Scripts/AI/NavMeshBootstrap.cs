using UnityEngine;
using UnityEngine.AI;

namespace RangBarse.AI
{
    /// <summary>
    /// Registers a baked <see cref="NavMeshData"/> asset at runtime so NavMesh agents
    /// can navigate the ground, staircases, and balconies without requiring extra packages.
    /// </summary>
    [DefaultExecutionOrder(-500)]
    public class NavMeshBootstrap : MonoBehaviour
    {
        [SerializeField] private NavMeshData navMeshData;
        private NavMeshDataInstance instance;

        private void OnEnable()
        {
            if (navMeshData != null && !instance.valid)
            {
                instance = NavMesh.AddNavMeshData(navMeshData, transform.position, transform.rotation);
            }
        }

        private void OnDisable()
        {
            if (instance.valid)
            {
                instance.Remove();
            }
        }

        /// <summary>Assigns the baked NavMeshData asset from an editor setup script.</summary>
        public void SetNavMeshData(NavMeshData data)
        {
            navMeshData = data;
        }
    }
}
