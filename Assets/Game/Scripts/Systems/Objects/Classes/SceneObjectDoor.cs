using UnityEngine;
using DG.Tweening;

[CreateAssetMenu(fileName = "SceneObjectActionDoor", menuName = "Custom/Actions/SceneObjectActionDoor")]
public class SceneObjectActionDoor : ActionData
{
    [SerializeField] private float closedAngle = 0;
    [SerializeField] private float openedAngle = -90;
    public override void Act(Transform[] arguments)
    {   
        Transform body = arguments[0];

        Quaternion closed = Quaternion.Euler(-90,0,closedAngle);
        Quaternion opened = Quaternion.Euler(-90,0,openedAngle);
        
        bool isOpen = Quaternion.Angle(body.localRotation, closed) > Quaternion.Angle(body.localRotation, opened);


        body.DOLocalRotateQuaternion(isOpen ? closed : opened, 0.35f).SetEase(Ease.InOutCubic);
    }
}