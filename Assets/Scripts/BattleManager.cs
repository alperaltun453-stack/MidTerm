using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    private static bool skipMenu = false;
    public GameObject menuPanel;
    public GameObject hudRoot;
    public Text countdownText;
    public GameObject[] worldObjects;
    public SpriteRenderer backgroundRenderer;

    [Header("Animators")]
    public Animator p1Animator;
    public Animator enemyAnimator;

    [Header("UI")]
    public Text enemyHealthText;
    public Text p1HealthText;
    public Image enemyHealthBar;
    public Image p1HealthBar;
    public Button attack1Button;
    public Button attack2Button;
    public Button enemyAttackButton;
    public GameObject gameOverPanel;
    public GameObject losePanel;

    [Header("Particle Effects (next to the enemy)")]
    public ParticleSystem effectFront;
    public ParticleSystem effectSide;

    [Header("Damage")]
    public int attack1Damage = 10;
    public int attack2Damage = 20;
    public int enemyCounterDamage = 15;
    public int enemyDirectDamage = 25;

    [Header("Health")]
    public int maxHealth = 100;
    public int p1Health = 100;
    public int enemyHealth = 100;

    private bool busy = false;
    private bool gameOver = false;

    private void Start()
    {
        p1Health = maxHealth;
        enemyHealth = maxHealth;
        if (backgroundRenderer != null) backgroundRenderer.color = Color.white;
        if (countdownText != null) countdownText.gameObject.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (effectFront != null) effectFront.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (effectSide != null) effectSide.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        UpdateUI();
        if (skipMenu)
        {
            skipMenu = false;
            PlayGame();
        }
        else
        {
            ShowMenu();
        }
    }

    public void ShowMenu()
    {
        menuPanel.SetActive(true);
        hudRoot.SetActive(false);
        SetWorldVisible(false);
    }

    public void PlayGame()
    {
        menuPanel.SetActive(false);
        hudRoot.SetActive(true);
        SetWorldVisible(true);
        StartCoroutine(CountdownRoutine());
    }

    // 3 - 2 - 1 - GO! before the fight starts
    private IEnumerator CountdownRoutine()
    {
        busy = true;
        SetButtons(false);
        countdownText.gameObject.SetActive(true);

        string[] steps = { "3", "2", "1", "GO!" };
        for (int i = 0; i < steps.Length; i++)
        {
            countdownText.text = steps[i];
            if (steps[i] == "GO!") countdownText.color = new Color(0.4f, 1f, 0.4f);
            else countdownText.color = new Color(1f, 0.85f, 0.3f);

            float timer = 0f;
            while (timer < 0.8f)
            {
                float scale = Mathf.Lerp(1.6f, 1f, timer / 0.25f);
                countdownText.transform.localScale = Vector3.one * Mathf.Max(scale, 1f);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        countdownText.gameObject.SetActive(false);
        busy = false;
        SetButtons(true);
    }

    public void SetWorldVisible(bool value)
    {
        foreach (GameObject go in worldObjects)
        {
            if (go != null) go.SetActive(value);
        }
    }

    public void ShakeScreen(float duration, float magnitude)
    {
        StopCoroutine("ShakeRoutine");
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        Transform cam = Camera.main.transform;
        Vector3 origin = new Vector3(0f, 0f, cam.position.z);
        float timer = 0f;
        while (timer < duration)
        {
            float fade = 1f - timer / duration;
            Vector2 offset = Random.insideUnitCircle * magnitude * fade;
            cam.position = origin + new Vector3(offset.x, offset.y, 0f);
            timer += Time.deltaTime;
            yield return null;
        }
        cam.position = origin;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Attack1()
    {
        PlayerAttack(attack1Damage, "Attack1", effectFront);
    }

    public void Attack2()
    {
        PlayerAttack(attack2Damage, "Attack2", effectSide);
    }

    public void EnemyAttack()
    {
        if (busy || gameOver) return;
        StartCoroutine(EnemyAttackRoutine(enemyDirectDamage));
    }

    private IEnumerator EnemyAttackRoutine(int damage)
    {
        busy = true;
        SetButtons(false);
        enemyAnimator.SetTrigger("Attack");
        yield return new WaitForSeconds(0.3f);
        P1ApplyDamage(damage);
        if (gameOver) yield break;
        yield return new WaitForSeconds(0.35f);
        busy = false;
        SetButtons(true);
    }

    public void PlayerAttack(int damage, string attackTrigger, ParticleSystem effect)
    {
        if (busy || gameOver) return;
        StartCoroutine(AttackRoutine(damage, attackTrigger, effect));
    }

    private IEnumerator AttackRoutine(int damage, string attackTrigger, ParticleSystem effect)
    {
        busy = true;
        SetButtons(false);
        p1Animator.SetTrigger(attackTrigger);

        yield return new WaitForSeconds(0.35f);

        if (effect != null) effect.Play(true);
        EnemyTakeDamage(damage);

        if (gameOver) yield break;

        yield return new WaitForSeconds(0.6f);
        P1TakeDamage(enemyCounterDamage);

        if (gameOver) yield break;

        yield return new WaitForSeconds(0.3f);
        busy = false;
        SetButtons(true);
    }

    public void EnemyTakeDamage(int damage)
    {
        enemyHealth = Mathf.Max(enemyHealth - damage, 0);
        UpdateUI();
        if (damage >= attack2Damage) ShakeScreen(0.3f, 0.3f);
        else ShakeScreen(0.2f, 0.15f);

        if (enemyHealth <= 0)
        {
            enemyAnimator.SetTrigger("Death");
            ShowWin();
        }
        else
        {
            enemyAnimator.SetTrigger("Hurt");
        }
    }

    public void P1TakeDamage(int damage)
    {
        if (gameOver) return;
        enemyAnimator.SetTrigger("Attack");
        P1ApplyDamage(damage);
    }

    private void P1ApplyDamage(int damage)
    {
        p1Health = Mathf.Max(p1Health - damage, 0);
        UpdateUI();
        ShakeScreen(0.22f, 0.18f);

        if (p1Health <= 0)
        {
            p1Animator.SetTrigger("Death");
            ShowLose();
        }
        else
        {
            p1Animator.SetTrigger("Hurt");
        }
    }

    public void UpdateUI()
    {
        enemyHealthText.text = "Bat HP: " + enemyHealth + " / " + maxHealth;
        p1HealthText.text = "Player 1 HP: " + p1Health + " / " + maxHealth;
        enemyHealthBar.fillAmount = (float)enemyHealth / maxHealth;
        p1HealthBar.fillAmount = (float)p1Health / maxHealth;
        enemyHealthBar.color = HealthColor(enemyHealthBar.fillAmount);
        p1HealthBar.color = HealthColor(p1HealthBar.fillAmount);
    }

    private Color HealthColor(float fill)
    {
        if (fill > 0.5f) return Color.Lerp(new Color(0.95f, 0.8f, 0.15f), new Color(0.25f, 0.85f, 0.3f), (fill - 0.5f) * 2f);
        return Color.Lerp(new Color(0.9f, 0.2f, 0.15f), new Color(0.95f, 0.8f, 0.15f), fill * 2f);
    }

    public void SetButtons(bool value)
    {
        if (attack1Button != null) attack1Button.interactable = value;
        if (attack2Button != null) attack2Button.interactable = value;
        if (enemyAttackButton != null) enemyAttackButton.interactable = value;
    }

    public void ShowWin()
    {
        gameOver = true;
        SetButtons(false);
        StartCoroutine(EndGameRoutine(gameOverPanel, new Color(1f, 0.88f, 0.4f, 1f)));
    }

    public void ShowLose()
    {
        gameOver = true;
        SetButtons(false);
        StartCoroutine(EndGameRoutine(losePanel, new Color(0.85f, 0.28f, 0.28f, 1f)));
    }

    private IEnumerator EndGameRoutine(GameObject panelToOpen, Color targetBgColor)
    {
        yield return new WaitForSeconds(0.8f);
        float elapsed = 0f;
        Color startCol = backgroundRenderer != null ? backgroundRenderer.color : Color.white;
        while (elapsed < 0.4f)
        {
            elapsed += Time.deltaTime;
            if (backgroundRenderer != null) backgroundRenderer.color = Color.Lerp(startCol, targetBgColor, elapsed / 0.4f);
            yield return null;
        }
        if (backgroundRenderer != null) backgroundRenderer.color = targetBgColor;
        if (panelToOpen != null) panelToOpen.SetActive(true);
    }

    public void BackToMenu()
    {
        skipMenu = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartGame()
    {
        skipMenu = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
