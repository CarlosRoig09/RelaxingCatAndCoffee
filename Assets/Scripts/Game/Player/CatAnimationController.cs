using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatAnimationController : GameBehaviour
{
    private Animator _anim;
    private Rigidbody2D _rb2d;
    private float _idleTime;
    [SerializeField]
    private float _idleMaxTime;
    // Start is called before the first frame update
    protected override void StartBehaviour()
    {
        _anim = GetComponent<Animator>();
        _rb2d = GetComponent<Rigidbody2D>();
        _idleTime = 0;
    }

    // Update is called once per frame
    protected override void LateUpdateBehaviour(float deltaTime)
    {
        _anim.SetFloat("Movement", _rb2d.linearVelocity.x);
        if (_rb2d.linearVelocity.x == 0)
        {
            _anim.SetBool("Idle", true);
            if (_idleTime < _idleMaxTime)
                _idleTime += Time.deltaTime;
            else
                _idleTime = 0;
        }
        else
        {
            _anim.SetBool("Idle", false);
            _idleTime = 0;
        }
        _anim.SetFloat("Time", _idleTime);
    }

    public void ChangeLayer(int layer, float weight)
    {
        _anim.SetLayerWeight(layer, weight);
    }

    public void StartMiauAttack()
    {
        _anim.SetBool("Attack",true);
    }

    public void RegulateAttack()
    {
        _anim.SetBool("CalledAttack", true);
    }

    public void EndMiauAttack()
    {
        _anim.SetBool("CalledAttack",false);
        _anim.SetBool("Attack", false);
    }

    public void SetSkinAnimations(AnimationClip idle, AnimationClip lateIdle, AnimationClip rightWalk, AnimationClip leftWalk, AnimationClip Attack)
    {
        AnimatorOverrideController aoc = new AnimatorOverrideController(_anim.runtimeAnimatorController);
        AnimationClipOverrides clipOverrides = new AnimationClipOverrides(aoc.overridesCount);
        aoc.GetOverrides(clipOverrides);
        clipOverrides["PinkIdle"] = idle;
        clipOverrides["PinkLateIdle"] = lateIdle;
        clipOverrides["PinkRunLeft"] = leftWalk;
        clipOverrides["PinkRunRight"] = rightWalk;
        clipOverrides["PinkAttack"] = Attack;
        aoc.ApplyOverrides(clipOverrides);
        _anim.runtimeAnimatorController = aoc;
    }
}


public class AnimationClipOverrides : List<KeyValuePair<AnimationClip, AnimationClip>>
{
    public AnimationClipOverrides(int capacity) : base(capacity) { }

    public AnimationClip this[string name]
    {
        get { return this.Find(x => x.Key.name.Equals(name)).Value; }
        set
        {
            int index = this.FindIndex(x => x.Key.name.Equals(name));
            if (index != -1)
                this[index] = new KeyValuePair<AnimationClip, AnimationClip>(this[index].Key, value);
        }
    }
}
