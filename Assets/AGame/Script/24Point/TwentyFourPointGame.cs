using System;
using System.Collections.Generic;
using UnityEngine;

public static class TwentyFourPointGame 
{
    private static int[] currentNumbers = new int[4];
    private const int TARGET_VALUE = 24;

    // 生成新的24点题目（1-13随机整数，确保有解）
    public static int[] GenerateNewNumbers()
    {
        const int maxAttempts = 100; // 最大尝试次数，防止无限循环
        int attempts = 0;
        
        while (attempts < maxAttempts)
        {
            // 生成4个1-13的随机整数
            for (int i = 0; i < 4; i++)
            {
                currentNumbers[i] = UnityEngine.Random.Range(1, 14); // 整数范围：1-13
            }
            // 检查当前组合是否有解
            if (TrySolve(out _))
            {
                return currentNumbers; // 找到有解组合，返回
            }
            
            attempts++;
        }
        
        // 极端情况：多次尝试后仍无解，返回默认有解组合(1,3,4,6)
        Debug.LogWarning("超过最大尝试次数，使用默认有解组合");
        currentNumbers = new int[] { 6, 6, 6, 6 };
        return currentNumbers;
    }

    // 检查当前数字是否有解，并返回解算表达式
    public static bool TrySolve(out string solution)
    {
        List<ValueWithExpression> initialValues = new List<ValueWithExpression>();
        foreach (var num in currentNumbers)
        {
            initialValues.Add(new ValueWithExpression(num, num.ToString()));
        }

        return TryCombineNumbers(initialValues, out solution);
    }

    // 递归组合数字和运算符尝试解算24点
    private static bool TryCombineNumbers(List<ValueWithExpression> values, out string solution)
    {
        // 只剩一个数字时检查是否接近24
        if (values.Count == 1)
        {
            if (values[0].Value == TARGET_VALUE)
            {
                solution = values[0].Expression;
                return true;
            }
            solution = null;
            return false;
        }

        // 尝试所有可能的数字对组合
        for (int i = 0; i < values.Count; i++)
        {
            for (int j = 0; j < values.Count; j++)
            {
                if (i == j) continue; // 跳过相同数字

                // 获取两个待组合的数字
                ValueWithExpression a = values[i];
                ValueWithExpression b = values[j];

                // 创建剩余数字列表
                List<ValueWithExpression> remaining = new List<ValueWithExpression>();
                for (int k = 0; k < values.Count; k++)
                {
                    if (k != i && k != j) remaining.Add(values[k]);
                }

                // 尝试所有运算符组合
                if (TryOperation(a, b, remaining, "+", (x, y) => x + y, out solution)) return true;
                if (TryOperation(a, b, remaining, "-", (x, y) => x - y, out solution)) return true;
                if (TryOperation(a, b, remaining, "×", (x, y) => x * y, out solution)) return true;
                // 除法新增整除性检查：确保被除数能被除数整除（无小数）
                if (b.Value != 0 && (int)a.Value % (int)b.Value == 0 && TryOperation(a, b, remaining, "÷", (x, y) => x / y, out solution)) return true;
            }
        }

        solution = null;
        return false;
    }

    // 执行单个运算并递归检查
    private static bool TryOperation(ValueWithExpression a, ValueWithExpression b, List<ValueWithExpression> remaining, 
                             string opSymbol, Func<float, float, float> opFunc, out string solution)
    {
        float resultValue = opFunc(a.Value, b.Value);
        string resultExpr = $"({a.Expression}{opSymbol}{b.Expression})";
        
        List<ValueWithExpression> newValues = new List<ValueWithExpression>(remaining);
        newValues.Add(new ValueWithExpression(resultValue, resultExpr));
        
        return TryCombineNumbers(newValues, out solution);
    }

    // 存储数值和对应的表达式
    private struct ValueWithExpression
    {
        public float Value;
        public string Expression;

        public ValueWithExpression(float value, string expression)
        {
            Value = value;
            Expression = expression;
        }
    }

    // 调试用：打印当前题目和解法
    public static string DebugPrintProblem(int[] nums)
    {
        string numbersStr = string.Join(", ", nums);
        if (TrySolve(out string solution))
        {
            ADebug.Log($"24点题目: {numbersStr}\n解法: {solution} = 24");
            return solution;
        }
        else
        {
            ADebug.Log($"24点题目: {numbersStr}\n无解");
            return "";
        }
    }
}