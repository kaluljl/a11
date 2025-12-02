using UnityEngine;
using System;
using System.Collections.Generic;

namespace VirtualCharacter.Character
{
    /// <summary>
    /// 状态机 - 管理虚拟人物的行为状态转换
    /// 使用状态模式实现Idle/Interact/Sleep等状态管理
    /// </summary>
    public class StateMachine
    {
        private IState _currentState;
        private Dictionary<Type, IState> _states = new Dictionary<Type, IState>();

        /// <summary>
        /// 当前状态
        /// </summary>
        public IState CurrentState => _currentState;

        /// <summary>
        /// 状态改变事件
        /// </summary>
        public event Action<IState, IState> OnStateChanged;

        /// <summary>
        /// 注册状态
        /// </summary>
        public void RegisterState<T>(T state) where T : IState
        {
            Type stateType = typeof(T);
            if (!_states.ContainsKey(stateType))
            {
                _states.Add(stateType, state);
            }
        }

        /// <summary>
        /// 切换状态
        /// </summary>
        public void ChangeState<T>() where T : IState
        {
            Type stateType = typeof(T);
            
            if (!_states.TryGetValue(stateType, out IState newState))
            {
                Debug.LogError($"[StateMachine] 状态未注册: {stateType.Name}");
                return;
            }

            IState previousState = _currentState;

            // 退出当前状态
            _currentState?.Exit();

            // 进入新状态
            _currentState = newState;
            _currentState.Enter();

            // 触发状态改变事件
            OnStateChanged?.Invoke(previousState, _currentState);

            Debug.Log($"[StateMachine] 状态切换: {previousState?.GetType().Name ?? "None"} -> {_currentState.GetType().Name}");
        }

        /// <summary>
        /// 更新当前状态
        /// </summary>
        public void Update()
        {
            _currentState?.Update();
        }

        /// <summary>
        /// 固定更新当前状态
        /// </summary>
        public void FixedUpdate()
        {
            _currentState?.FixedUpdate();
        }
    }

    /// <summary>
    /// 状态接口
    /// </summary>
    public interface IState
    {
        /// <summary>
        /// 进入状态
        /// </summary>
        void Enter();

        /// <summary>
        /// 更新状态
        /// </summary>
        void Update();

        /// <summary>
        /// 固定更新
        /// </summary>
        void FixedUpdate();

        /// <summary>
        /// 退出状态
        /// </summary>
        void Exit();
    }

    /// <summary>
    /// 空闲状态
    /// </summary>
    public class IdleState : IState
    {
        private readonly AnimationController _animationController;

        public IdleState(AnimationController animationController)
        {
            _animationController = animationController;
        }

        public void Enter()
        {
            _animationController?.PlayAnimation("Idle", loop: true);
            Debug.Log("[IdleState] 进入空闲状态");
        }

        public void Update() { }

        public void FixedUpdate() { }

        public void Exit()
        {
            Debug.Log("[IdleState] 退出空闲状态");
        }
    }

    /// <summary>
    /// 交互状态
    /// </summary>
    public class InteractState : IState
    {
        private readonly AnimationController _animationController;

        public InteractState(AnimationController animationController)
        {
            _animationController = animationController;
        }

        public void Enter()
        {
            Debug.Log("[InteractState] 进入交互状态");
        }

        public void Update() { }

        public void FixedUpdate() { }

        public void Exit()
        {
            Debug.Log("[InteractState] 退出交互状态");
        }
    }

    /// <summary>
    /// 睡眠状态
    /// </summary>
    public class SleepState : IState
    {
        private readonly AnimationController _animationController;

        public SleepState(AnimationController animationController)
        {
            _animationController = animationController;
        }

        public void Enter()
        {
            _animationController?.PlayAnimation("Sleep", loop: true);
            Debug.Log("[SleepState] 进入睡眠状态");
        }

        public void Update() { }

        public void FixedUpdate() { }

        public void Exit()
        {
            Debug.Log("[SleepState] 退出睡眠状态");
        }
    }
}
