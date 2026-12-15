using UnityEngine;

[CreateAssetMenu(fileName = "SkinData.asset", menuName = "ScriptableObjects/Data/SkinData")]
public class SkinData : ScriptableObject
{
    public string NameCode;
    public int MoneyRequired;
    public AnimationClip IdleAnimation;
    public AnimationClip IdleTransitionAnimation;
    public AnimationClip LateIdleAnimation;
    public AnimationClip LeftRun;
    public AnimationClip RightRun;
    public AnimationClip Attack;
}
