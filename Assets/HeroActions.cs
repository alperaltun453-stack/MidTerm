using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HeroActions : MonoBehaviour
{
    [Header("Health Bars")]
    public Transform playerHealthBar;
    public Transform lightBanditHealthBar;

    [Header("Animators")]
    public Animator playerAnimator;
    public Animator lightBanditAnimator;

    [Header("Health")]
    public float Health = 100f;
    public float LightBanditHealth = 80f;

    private float maxPlayerHealth;
    private float maxLightBanditHealth;

    private void Start()
    {
        maxPlayerHealth = Health;
        maxLightBanditHealth = LightBanditHealth;

        HealthText.text = "Health: " + Health.ToString();
        LightBanditHealthText.text = "Health: " + LightBanditHealth.ToString();
    }

    [Header("Effects & UI")]
    public GameObject hitEffect;
    public GameObject hitEffectBandit;
    public GameObject WinEffect;
    public TextMeshProUGUI HealthText;
    public TextMeshProUGUI BigBanditHealthText;
    public TextMeshProUGUI LightBanditHealthText;
    public TextMeshProUGUI WinTheGameText;
    public TextMeshProUGUI LoseTheGameText;
    public GameObject LoseEffect;
    public GameObject WinPanel;
    public GameObject LosePanel;

    private void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame) PlayerAttack1();
        if (Keyboard.current.wKey.wasPressedThisFrame) PlayerAttack2();
        if (Keyboard.current.pKey.wasPressedThisFrame) LightBanditAttack2();
        if (Keyboard.current.oKey.wasPressedThisFrame) LightBanditAttack1();
    }

    public void PlayerAttack1()
    {
        if (Health <= 0) return;
        playerAnimator.SetTrigger("Attack1");
        LightBanditHurt();
    }

    public void PlayerAttack2()
    {
        if (Health <= 0) return;
        playerAnimator.SetTrigger("Attack2");
        LightBanditHurt();
    }

    public void PlayerDeath()
    {
        playerAnimator.SetBool("Death", true);
        Debug.Log("Player Health: " + Health);
    }

    public void PlayerHurt()
    {
        if (Health <= 0) return;

        playerAnimator.SetTrigger("Hurt");
        Health = Mathf.Max(Health - 20, 0);

        HealthText.text = "Health: " + Health.ToString();

        if (playerHealthBar != null)
        {
            float oran = Health / maxPlayerHealth;
            playerHealthBar.localScale = new Vector3(
                oran,
                playerHealthBar.localScale.y,
                playerHealthBar.localScale.z
            );
        }

        Debug.Log("Current Player Health: " + Health);

        if (Health <= 0)
        {
            Debug.Log("LOSE PANEL CONDITION ENTERED!");

            PlayerDeath();
            HealthText.text = "U died stupido";
            LoseTheGameText.gameObject.SetActive(true);
            LoseEffect.SetActive(true);
            LosePanel.gameObject.SetActive(true);
        }
        else
        {
            hitEffect.SetActive(true);
        }
    }

    public void LightBanditAttack1()
    {
        if (LightBanditHealth <= 0) return;

        lightBanditAnimator.SetTrigger("LightAttack");
        PlayerHurt();
    }

    public void LightBanditAttack2()
    {
        if (LightBanditHealth <= 0) return;

        lightBanditAnimator.SetTrigger("LightAttack2");
        PlayerHurt();
    }

    public void LightBanditDeath()
    {
        lightBanditAnimator.SetBool("BanditDeath", true);
        Debug.Log("Light Bandit Health: " + LightBanditHealth);
    }

    public void LightBanditHurt()
    {
        if (LightBanditHealth <= 0) return;

        lightBanditAnimator.SetTrigger("BanditHurt");
        LightBanditHealth = Mathf.Max(LightBanditHealth - 20, 0);

        LightBanditHealthText.text = "Health: " + LightBanditHealth.ToString();

        if (lightBanditHealthBar != null)
        {
            float oran = LightBanditHealth / maxLightBanditHealth;
            lightBanditHealthBar.localScale = new Vector3(
                oran,
                lightBanditHealthBar.localScale.y,
                lightBanditHealthBar.localScale.z
            );
        }

        Debug.Log("Current Bandit Health: " + LightBanditHealth);

        if (LightBanditHealth <= 0)
        {
            Debug.Log("WIN PANEL CONDITION ENTERED!");

            LightBanditDeath();
            LightBanditHealthText.text = "Bandit died";
            WinTheGameText.gameObject.SetActive(true);
            WinEffect.SetActive(true);
            WinPanel.gameObject.SetActive(true);
        }
        else
        {
            hitEffectBandit.SetActive(true);
        }
    }
}