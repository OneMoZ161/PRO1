using UnityEngine;
using UnityEngine.UI;

public class TankHealth : MonoBehaviour
{
    public float StartingHealth = 100f;          
    public Slider Slider;                        
    public Image FillImage;                      
    public Color FullHealthColor = Color.green;
    public Color MiddleHealthColor = Color.yellow;
    public Color LowHealthColor = Color.red;    
    public GameObject ExplosionPrefab;


    private AudioSource ExplosionAudio;
    private ParticleSystem ExplosionParticles;
    private float CurrentHealth;
    private bool TankDead;


    private void Awake()
    {
        ExplosionParticles = Instantiate(ExplosionPrefab).GetComponent<ParticleSystem>();
        ExplosionAudio = ExplosionParticles.GetComponent<AudioSource>();

        ExplosionParticles.gameObject.SetActive(false);
    }


    private void OnEnable()
    {
        CurrentHealth = StartingHealth;
        SetHealthUI();
        TankDead = false;

        
    }


    public void TakeDamage(float amount)
    {
        CurrentHealth -= amount;
        SetHealthUI();
        OnDeath();

    }


    private void SetHealthUI()
    {
        Slider.value = CurrentHealth;

        //FillImage.color = Color.Lerp(LowHealthColor, FullHealthColor, CurrentHealth / StartingHealth);

        if (CurrentHealth >= 70f)
        {
            FillImage.color = FullHealthColor;
        }
        else if (CurrentHealth >= 30f && CurrentHealth < 70)
        {
            FillImage.color = MiddleHealthColor;
        }
        else
        {
            FillImage.color = LowHealthColor;
        }

    }


    private void OnDeath()
    {
        if (CurrentHealth <= 0f)
        {
            TankDead = true;
            
            ExplosionParticles.transform.position = transform.position;
            ExplosionParticles.gameObject.SetActive(true);
            ExplosionParticles.Play();
            ExplosionAudio.Play();
            gameObject.SetActive(false);
        }
    }
}