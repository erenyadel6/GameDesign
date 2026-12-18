using System.Collections;
using UnityEditor;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth;
    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;

    [Header("iFrames")]
    [SerializeField] private float iFramesDuration;
    [SerializeField] private int numberOfFlashes;
    [SerializeField] private SpriteRenderer spriteRend;
    [SerializeField] private int playerLayer;
    [SerializeField] private int enemyLayer;
    private bool invulnerable;

    [Header("Components")]
    [SerializeField] private Behaviour[] components;

    [Header("Death Sound")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip hurtSound;


    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        if (spriteRend == null)
            spriteRend = GetComponent<SpriteRenderer>();
    }
    public void TakeDamage(float _damage)
    {
        if (invulnerable) return;
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            anim.SetTrigger("hurt");
            StartCoroutine(Invulnerability());
            //iframes
            SoundManager.instance.PlaySound(hurtSound);
        }
        else
        {
            if (!dead)
            {
                dead = true;

                foreach (Behaviour component in components)
                {
                    if (component != null)
                        component.enabled = false;
                }

                SetAnimatorBoolIfExists("grounded", true);
                anim.SetTrigger("die");

                SoundManager.instance.PlaySound(deathSound);
            }
        }
        //else
        //{
        //    if (!dead)
        //    {

        //        //Deactivate all attached component classes
        //        foreach (Behaviour component in components)
        //            component.enabled = false;

        //        SetAnimatorBoolIfExists("grounded", true);
        //        anim.SetTrigger("die");


        //        ////Player
        //        //if (GetComponent<playerMovement>()  != null) 
        //        //    GetComponent<playerMovement>().enabled = false;

        //        ////Enemy
        //        //if(GetComponentInParent<EnemyPatrol>() != null)
        //        //    GetComponentInParent<EnemyPatrol>().enabled = false;

        //        //if(GetComponent<MeleeEnemy>() != null)
        //        //    GetComponent<MeleeEnemy>().enabled = false;

        //        dead = true;
        //        SoundManager.instance.PlaySound(deathSound);
        //    }
        //}
    }
    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
    }
    public void Respawn()
    {
        dead = false;
        AddHealth(startingHealth);
        anim.ResetTrigger("die");
        anim.Play("idle-01");
        StartCoroutine(Invulnerability());
        foreach (Behaviour component in components)
            component.enabled = true;
    }
    private IEnumerator Invulnerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);

        float flashDelay = iFramesDuration / (numberOfFlashes * 2);

        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRend.color = new Color(1f, 0f, 0f, 0.5f);
            yield return new WaitForSeconds(flashDelay);

            spriteRend.color = Color.white;
            yield return new WaitForSeconds(flashDelay);
        }

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);
        invulnerable = false;
    }
    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
    private void SetAnimatorBoolIfExists(string paramName, bool value)
    {
        if (anim == null) return;

        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName && param.type == AnimatorControllerParameterType.Bool)
            {
                anim.SetBool(paramName, value);
                break;
            }
        }
    }
}