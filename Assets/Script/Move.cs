using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
public class Move : MonoBehaviour
{
    public AudioSource audioSource;
    public int recources;
    public GameObject Light;

    public GameObject interaction;
    public GameObject deathMenu;
    public GameObject fensingBlock;
    public Animator hint;
    public Text textHint;
    public Player player;
    
    public int speed;
    public int hp;
    private int maxHp = 200;
    public int xp;
    [SerializeField] public int needXp = 50;
    public int coin;
    public int level;

    public bool hide;
    public bool blocked = true;
    [SerializeField] public bool firstTime;
    public bool[] locations;
    //0 - хаб
    //1 - затопленный порт
    //2 - заросший оазис
    //3 - окровавленная тропа
    //4 - арканитовая пещера
    public bool maxLight;
    public bool book;
    public bool fencing;
    public bool lizardkey;
    public bool Amphibianbag;
    public bool arcana;

    public List<Quest> activeQuests = new List<Quest>();

    public SkillTreeManager skillTreeManager;

    [SerializeField] public GameObject Battle;
    public SpriteRenderer spriterenderer;
    public Transform maincamera;
    public Animator animator;
    public Transform lastCampfire;
    public Slider xpslider;
    public Slider hpslider;
    public Text xpText;
    public Text hpText;
    public MainCameraa MainCameraa;

    //public Light2D pointLight;
    public void EndQuest()
    {
        foreach (Quest quest in activeQuests)
        {
            if (quest.isActive && quest.goal.IsReached() && quest.returnQuest)
            {
                quest.returnQuest = false;
                xp += quest.xpReward;
                coin += quest.goldReward;
                quest.Complete();
                quest.isActive = false;
            }
        }
    }
    void Start()
    {
        player.LoadPlayer();
        player.sceneid = SceneManager.GetActiveScene().buildIndex;
        transform.position = lastCampfire.position;
        Debug.Log("Загрузка");
        MainCameraa = FindObjectOfType<MainCameraa>();
        if (firstTime && player.sceneid != 2)
        {
            transform.position = MainCameraa.teleportObject.transform.position;
            firstTime = false;
        }
        //PlayerData data = SaveSystem.LoadLastSave(); // Или LoadPlayer("имя_файла")
        //if (data != null && player != null)
        //{
            //SaveSystem.ApplyDataToPlayer(player, data);
        //}
    }
    void Update()
    {
        Debug.Log("Id: " + player.sceneid);
        if (maxLight)
        {
            Light.gameObject.SetActive(true);
        }
        if(fencing)
        {
            Destroy(fensingBlock);
        }
        hpText.text = hp.ToString() + " хп";
        xpText.text = xp.ToString() + " опыт";
        if(hp >= maxHp)
        {
            hp = maxHp;
        }
        if(hp <= 0)
        {
            blocked = true;
            animator.SetTrigger("Death");
            StartCoroutine(Death());
        }
        if (SceneManager.GetActiveScene().buildIndex == 5)
        {
            foreach (Quest quest in activeQuests)
            {
                if (quest.isActive)
                {
                    quest.goal.FindLocation();
                }
            }
        }
        foreach (Quest quest in activeQuests)
        {
            if (quest.isActive && quest.goal.IsReached())
            {
                quest.returnQuest = true;
            }
        }
        // spriterenderer.flipX = false;
        xpslider.value = xp;
        xpslider.maxValue = needXp;
        hpslider.value = hp;

        animator.SetBool("PRunUP", false);
        animator.SetBool("PRunDOWN", false);
        animator.SetBool("PRunRIGHT", false);
        if(blocked == false)
        {
            xpslider.gameObject.SetActive(true);
            hpslider.gameObject.SetActive(true);
            if (Input.GetKeyUp(KeyCode.C))
            {
                if (hide)
                {
                    //spriterenderer.color = Color.white;
                    //speed = 4;
                    //hide = false;
                }
                else
                {
                    //spriterenderer.color = Color.gray;
                    //speed = 2;
                    //hide = true;
                }
            }
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            if (Input.GetKey(KeyCode.A))
            {
                spriterenderer.flipX = true;
                animator.SetBool("PRunRIGHT", true);
                transform.Translate(Vector2.left * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.D))
            {
                spriterenderer.flipX = false;
                animator.SetBool("PRunRIGHT", true);
                transform.Translate(Vector2.right * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.W))
            {
                //spriterenderer.flipX = false;
                if (!state.IsName("PRunRIGHT"))
                {
                    animator.SetBool("PRunUP", true);
                }
                transform.Translate(Vector2.up * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.S))
            {
                //spriterenderer.flipX = false;
                if (!state.IsName("PRunRIGHT"))
                {
                    animator.SetBool("PRunDOWN", true);
                }
                transform.Translate(Vector2.down * speed * Time.deltaTime);
            }
        }
        else
        {
            xpslider.gameObject.SetActive(false);
            hpslider.gameObject.SetActive(false);
        }
        if (xp >= needXp)
        {
            LevelUP();
        }
    }
    public void WakeUp()
    {
        animator.SetTrigger("WakeUp");
        animator.SetBool("AreSleep", false);
    }
    public void Sleep()
    {
        animator.SetBool("AreSleep",true);
    }
    public void LevelUP()
    {
        hint.gameObject.SetActive(true);
        hint.SetTrigger("OnlyOne");
        textHint.text = "Новый уровень. + 1 очко навыков";
        level += 1;
        Debug.Log("Новый уровень");
        skillTreeManager.avaiblePoints += 1;
        xp = 0;
        needXp += needXp;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Explosion"))
        {
            hp -= 40;
        }
        if (collision.gameObject.CompareTag("DoorLocked") && lizardkey)
        {
            audioSource.Play();
            Destroy(collision.gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interaction"))
        {
            //hint.SetTrigger("end");
            //interaction.SetActive(false);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interaction"))
        {
            hint.SetTrigger("end");
            textHint.text = "F - что-бы взаимодеймствовать";
        }
        if (collision.gameObject.CompareTag("Barricade") && arcana)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                hint.SetTrigger("end");
                textHint.text = "F - что-бы уничтожить завал";
                interaction.SetActive(false);
                Destroy(collision);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Heal"))
        {
            hp += 20;
            Debug.Log("Отхил");
        }
        if (collision.gameObject.CompareTag("QuestItem"))
        {
            foreach (Quest quest in activeQuests)
            {
                if (quest.isActive && quest.goal.goalType == GoalType.Gathering)
                {
                    quest.goal.currentAmount += 1;
                }
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("recources"))
        {
            recources += 1;
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.CompareTag("Point"))
        {
            maincamera.transform.position = Vector3.MoveTowards(collision.transform.position, collision.transform.position, speed * Time.deltaTime);
        }
        if (collision.gameObject.CompareTag("DoorLocked") && lizardkey)
        {
            audioSource.Play();
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Door"))
        {
            Debug.Log("Уничтожена дверь");
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("EnemyPatrol"))
        {
            hint.SetTrigger("OnlyOne");
            textHint.text = "столкновение";
            blocked = true;
            Debug.Log("Иф");
            StartCoroutine(WaitForBatle());
        }
    }
    IEnumerator Death()
    {
        yield return new WaitForSeconds(2f);
        deathMenu.SetActive(true);
    }
    IEnumerator WaitForBatle()
    {
        yield return new WaitForSeconds(1.49f);
        hint.SetTrigger("end");
        Debug.Log("Корутина");
        blocked = false;
        Battle.SetActive(true);
    }
}
