using DG.Tweening;
using System.Collections;
using UnityEditor.Rendering.LookDev; // İhtiyacın yoksa bu satırı silebilirsin
using UnityEngine;

public class Fruit : MonoBehaviour
{
    public int fruitIndex;
    public GameObject mergeParticlePrefab; // 1. Buraya hazırladığın Particle Prefab'ını sürükle!

    private bool hasMerged;
    private Rigidbody2D rb;
    FruitManager manager;

    [SerializeField]
    private AudioClip popVoice;


    
    private void Awake()
    {
        manager = FindAnyObjectByType<FruitManager>();
       
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasMerged) return;
        if (!collision.gameObject.CompareTag("Fruits")) return;

        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();

        if (otherFruit == null) return;
        if (otherFruit.hasMerged) return;
        if (otherFruit.fruitIndex != fruitIndex) return;

        hasMerged = true;
        otherFruit.hasMerged = true;

        Merge(otherFruit);

        if(popVoice != null)
        {
            AudioSource.PlayClipAtPoint(popVoice, transform.position);
        }

    }

    void Merge(Fruit otherFruit)
    {
        Vector2 spawnPos = (transform.position + otherFruit.transform.position) / 2f;

        Score.instance.AddScore((fruitIndex + 1) * 10);

        StartCoroutine(HitPause());

        CameraShake.instance.Shake(0.08f, 0.06f);

        transform
            .DOScale(1.2f, 0.08f)
            .OnComplete(() =>
            {
                // 2. Tam meyveler yok olmadan ve yeni meyve doğmadan önce efekti yaratıyoruz
                GameObject particleObj = Instantiate(mergeParticlePrefab, spawnPos, Quaternion.identity);

                // 3. Meyvenin üzerindeki SpriteRenderer rengini alıp parçacıklara eşitliyoruz
                ParticleSystem ps = particleObj.GetComponent<ParticleSystem>();
              
                if (ps != null)
                {
                    var mainModule = ps.main;
                    mainModule.startColor = GetComponent<SpriteRenderer>().color;
                }
               
                // 4. Efekt bittikten 1 saniye sonra klonlanan nesneyi hafızadan siliyoruz
                Destroy(particleObj, 1f);

                FruitManager.instance.SpawnMergedFruit(
                    fruitIndex + 1,
                    spawnPos
                );

                Destroy(otherFruit.gameObject);
                Destroy(gameObject);
            });
      
    }

    IEnumerator HitPause()
    {
        Time.timeScale = 0.9f;
        yield return new WaitForSecondsRealtime(0.03f);
        Time.timeScale = 1f;
    }
}