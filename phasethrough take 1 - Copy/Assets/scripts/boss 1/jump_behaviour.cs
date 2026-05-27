using UnityEngine;

public class jump_behaviour : StateMachineBehaviour
{
    Rigidbody2D bossrb;
    public GameObject player;
    boss_walk boss_walk;
    public GameObject bossfeet;
  //  float x;
   // float vx;
  //  float vy;
  //  public Vector2 finalvelocity;
   // public bool jumpingnow = false;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        bossrb = animator.GetComponent<Rigidbody2D>();
        bossfeet = GameObject.FindGameObjectWithTag("bossfeet");
        player = GameObject.FindGameObjectWithTag("Player");
        bossrb.linearVelocity = Vector2.zero;
        bosscontroller bosscontroller = animator.GetComponent<bosscontroller>();
        bosscontroller.jump();

    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        bossrb.linearVelocity= Vector3.zero;
     //   bossrb.linearVelocity = Vector2.zero;
     //   GameObject crashparticle =  Instantiate(crash, bossfeet.transform.position, Quaternion.identity);
     // Rigidbody2D crb = crashparticle.GetComponent<Rigidbody2D>();
     //   crb.linearVelocity = new Vector3(10, 0, 0);
    }

    //void jumping()
    //{
    //    x = player.transform.position.x - bossrb.gameObject.transform.position.x;
    //    vy = Mathf.Sqrt(2 * 9.81f * 10f);
    //    float tup = vy / 9.81f;
    //    float Ttotal = tup * 2;
    //    vx = x / Ttotal;

//        bossrb.linearVelocity = new Vector2(vx, vy); 
  //  }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
