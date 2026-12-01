using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerUIWaves : MonoBehaviour
{
    private EnemyWaves enemyWaves;
    [SerializeField] private TMP_Text waveText;
    private float lastWaveAmount = -1f;
    private void Start()
    {
        enemyWaves = FindFirstObjectByType<EnemyWaves>();
        enemyWaves.currentWave = 0;
}
    private void Update()
    {
        if (enemyWaves != null && enemyWaves.currentWave != lastWaveAmount)
            waveText.text = $"wave: {enemyWaves.currentWave}";

       
    }
}
