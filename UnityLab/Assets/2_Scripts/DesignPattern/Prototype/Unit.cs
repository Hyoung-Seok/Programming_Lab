using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [Header("Components")] 
    [SerializeField] private TextMeshProUGUI stateUI;
    
    [Header("Config")]
    [SerializeField] private float maxHp = 100;
    [SerializeField] private float moveSpeed;

    private readonly List<Buff> _buffs = new List<Buff>();
    private float _curHp;
    private float _curMoveSpeed;

    private MainActions _actions;

    public void AddBuff(Buff prototype)
    {
        foreach (var b in _buffs)
        {
            if (b.BuffID == prototype.BuffID)
            {
                b.Refresh();
                return;
            }
        }
        
        var buff = prototype.Clone();
        buff.OnApply(this);
        _buffs.Add(buff);
    }
    
    public void TakeDamage(float damage)
    {
        _curHp -= damage;
    }

    private void Awake()
    {
        _actions = new MainActions();
    }
    
    private void OnEnable()
    {
        _actions.Unit.Enable();
        _curHp = maxHp;
    }

    private void OnDisable()
    {
        _actions.Unit.Disable();
    }

    private void OnDestroy()
    {
        _actions.Dispose();
    }

    private void Update()
    {
        var dt = Time.deltaTime;
        var speedModifier = 1f;
        
        for (var i = _buffs.Count - 1; i >= 0; i--)
        {
            if (!_buffs[i].TickAndCheckExpired(this, dt))
            {
                speedModifier *= _buffs[i].SpeedModifier;
                continue;
            }
            
            _buffs[i].OnRemove(this);
            _buffs.RemoveAt(i);
        }
        
        OnMove(speedModifier);
        UpdateUI();
        
        if(_curHp <= 0)
            OnDead();
    }

    private void OnMove(float speedModifier)
    {
        var input = _actions.Unit.Move.ReadValue<Vector2>();
        var dir = new Vector3(input.x, 0, input.y);
        _curMoveSpeed = moveSpeed * speedModifier;
        
        transform.Translate(dir * (_curMoveSpeed * Time.deltaTime));
    }

    private void UpdateUI()
    {
        var curBuff = " ";
        var remainingTime = " ";
        var state = $"체력 : {_curHp:F1} / 최고속도 : {_curMoveSpeed:F1} \n";

        foreach (var buff in _buffs)
        {
            curBuff += buff.BuffName + " ";
            remainingTime += buff.Remaining.ToString("F1") + " ";
        }

        stateUI.text = $"{state} 현재 버프 목록 : {curBuff} \n 남은 시간 : {remainingTime}";
    }
    
    private void OnDead()
    {
        for (var i = _buffs.Count - 1; i >= 0; i--)
        {
            _buffs[i].OnRemove(this);
            _buffs.RemoveAt(i);
        }
        
        gameObject.SetActive(false);
    }
}
