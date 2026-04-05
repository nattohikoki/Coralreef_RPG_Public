using UnityEngine;

namespace _GameData_Coralreef.Scripts.Battle
{
    public class GridData : MonoBehaviour
    {
        [SerializeField]
        public float gridWidth;
        [SerializeField]
        public float gridHeight;
        [SerializeField]
        public int gridNum_x;
        [SerializeField]
        public int gridNum_y;
        [SerializeField]
        public float gridLeftmostPos;
        [SerializeField]
        public float gridRightmostPos;
        [SerializeField]
        public float gridUppermostPos;
        [SerializeField]
        public float gridLowermostPos;
        [SerializeField]
        public float gridUpperOffset;
        [SerializeField]
        public float gridLowerOffset;
        [SerializeField]
        public float gridLeftOffset;
        [SerializeField]
        public float gridRightOffset;
    }

}
