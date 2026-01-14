
public class ExpressionsData
{
    public ExpressionsState state;

    public CardItem card1;
    public CardItem card2;
    // public OperatorType operatorType;
    public OperatorItem operatorItem;

    public int Result
    {
        get
        {
            switch (operatorItem.operatorType)
            {
                case OperatorType.Add:
                    return card1.num + card2.num;
                case OperatorType.Subtract:
                    return card1.num - card2.num;
                case OperatorType.Multiply:
                    return card1.num * card2.num;
                case OperatorType.Divide:
                    return card1.num / card2.num;
                default:
                    return 0;
            }
        }
    }

    public ExpressionsData()
    {
        Reset();
    }

    public void Reset()
    {
        state = ExpressionsState.None;
        card1 = null;
        card2 = null;
        operatorItem = null;
    }
    
    public bool AddNum(CardItem card)
    {
        switch (state)
        {
            case ExpressionsState.None:
                state = ExpressionsState.Left;
                card1 = card;
                return true;
            case ExpressionsState.Middle:
                state = ExpressionsState.Right;
                card2 = card;
                return true;
            default:
                ADebug.Log("顺序错误");
                return false;
        }
    }
    
    public bool AddOperator(OperatorItem operatorItem)
    {
        if (state != ExpressionsState.Left && state != ExpressionsState.Middle) return false;
        state = ExpressionsState.Middle;
        if (this.operatorItem != null)
        {
            this.operatorItem.IsUsed = false;
        }
        this.operatorItem = operatorItem;
        return true;
    }
    
    public bool RemoveNum(CardItem cardItem)
    {
        if (state != ExpressionsState.Left && state != ExpressionsState.Right)
        {
            return false;
        }
        if (card1 == cardItem)
        {
            card1 = null;
            state = ExpressionsState.None;
        }
        else if (card2 == cardItem)
        {
            card2 = null;
            state = ExpressionsState.Middle;
        }
        return true;
    }
    
    public bool RemoveOperator(OperatorItem operatorItem)
    {
        if (state != ExpressionsState.Middle) return false;
        if (this.operatorItem.operatorType != operatorItem.operatorType) return false;
        state = ExpressionsState.Left;
        this.operatorItem.IsUsed = false;
        this.operatorItem = null;
        return true;
    }
}

public enum OperatorType
{
    Add,
    Subtract,
    Multiply,
    Divide,
}

public enum ExpressionsState
{
    None,
    Left,
    Middle,
    Right,
}
