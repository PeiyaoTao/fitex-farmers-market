public abstract class GameEvent { }

public class CurrencyChangeGameEvent : GameEvent 
{
    public int amount;

    public CurrencyChangeGameEvent(int amount) 
    {
        this.amount = amount;
    }
}

public class NotEnoughCurrencyGameEvent : GameEvent 
{
    public int amount;

    public NotEnoughCurrencyGameEvent(int amount) 
    {
        this.amount = amount;
    }
}

public class XPAddedGameEvent : GameEvent 
{
    public int amount;

    public XPAddedGameEvent(int amount) 
    {
        this.amount = amount;
    }
}

public class LevelChangedGameEvent : GameEvent 
{
    public int newLvl;

    public LevelChangedGameEvent(int currLvl) 
    {
        newLvl = currLvl;
    }
}

public class AddStepsGameEvent : GameEvent 
{
    public int amount;

    public AddStepsGameEvent(int amount) 
    {
        this.amount = amount;
    }
}