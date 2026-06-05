using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface ICondition
{
    bool Evaluate();
}

public class FuncCondition : ICondition
{
    System.Func<bool> func;

    public FuncCondition(System.Func<bool> func)
    {
        this.func = func;
    }

    public bool Evaluate()
    {
        return func();
    }
}

public class Int32Greater : IComparer<int>
{
    public int Compare(int x, int y)
    {
        return y.CompareTo(x);
    }
}

public class Int32Less : IComparer<int>
{
    public int Compare(int x, int y)
    {
        return x.CompareTo(y);
    }
}

public struct SerialNumber
{
    ulong value;

    public SerialNumber(ulong value)
    {
        this.value = value;
    }

    public static implicit operator ulong(SerialNumber serialNumber)
    {
        return serialNumber.value;
    }

    public static implicit operator SerialNumber(ulong value)
    {
        return new SerialNumber(value);
    }

    public bool IsValid()
    {
        return value != 0;
    }
}

public static class Helper
{
    public static SerialNumber GenerateSimpleSerialNumber()
    {
        return ulong.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + UnityEngine.Random.Range(0, 99999).ToString("D4"));
    }

    public static bool ElapsedEqual(float a, float b, float threshold = 0.001f)
    {
        return Mathf.Abs(a - b) < threshold;
    }

    public static IEnumerator WaitUntilAnimationFinished(Animator animator, string stateName, int layerIndex = 0)
    {
        yield return new WaitUntil(() => {
            return animator.IsInTransition(layerIndex) == false;
        });

        yield return new WaitUntil(() => {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
            return stateInfo.IsName(stateName) && stateInfo.normalizedTime >= 1f;
        });
    }

    public static IEnumerator WaitUntilAnimationFinished(Animator animator, int stateHash, int layerIndex = 0)
    {
        yield return new WaitUntil(() =>
        {
            return animator.IsInTransition(layerIndex) == false;
        });

        yield return new WaitUntil(() =>
        {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
            return stateInfo.shortNameHash == stateHash && stateInfo.normalizedTime >= 1f;
        });
    }

    public static Vector2 GetLocalPoint(Camera camera, RectTransform rectTransform, Vector3 position)
    {
        Vector2 screenPoint = camera.WorldToScreenPoint(position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform.parent as RectTransform, 
            screenPoint, 
            camera, 
            out var localPoint
        );

        return localPoint;
    }

    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static void SortAtLast<T>(IList<T> list, Comparison<T> comparison)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            if (comparison(list[i], list[i - 1]) < 0)
            {
                var temp = list[i];
                list[i] = list[i - 1];
                list[i - 1] = temp;
            }
            else
            {
                break;
            }
        }
    }

    public static int NextRepeat(int current, int max)
    {
        return (current + 1) % max;
    }

    public static int PreviousRepeat(int current, int max)
    {
        return (current - 1 + max) % max;
    }
}