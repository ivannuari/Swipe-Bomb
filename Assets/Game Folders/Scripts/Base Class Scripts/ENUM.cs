public enum GameState
{
    Loader,
    Menu,
    Options,
    Quit,
    Game,
    EndGame,
    Shop,
    Maps,
    Ranking,
    Quest
}

public enum PageName
{
    Loader,
    Menu, 
    Options,
    Game,
    EndGame,
    Shop,
    Maps,
    Ranking,
    Quest
}

public enum AdsCondition
{
    DoubleReward,
    FreeGift,
    ChangeName
}

public enum UpgradeCardType
{
    Damage,
    Explotion,
    Ice,
    Fire
}

public enum CurrenciesType
{
    Coin,
    Gem,
    Item,
    Coins,
    Gems
}

public enum WidgetName
{
    DailyReward,
    Profile,
    CannonCollection,
    BombCollection,
    GetItem
}

public enum RewardDayStatus
{
    Claimed,    // sudah diklaim
    Claimable,  // bisa diklaim sekarang
    Locked      // belum bisa, harus tunggu hari berikutnya
}

public enum QuestType
{
    KillMonster,
    CollectCoin,
    WinMatch,
    OpenLocker,
    UseSkill,
    PlayMatch
}

public enum Rank
{
    Beginner,
    Elite,
    Master,
    GrandMaster,
    Epic,
    Legend
}

public enum BombEffect
{
    Normal,
    Burn,
    Slow
}

public enum Rarity
{
    Common,
    Rare,
    Epic,
    Legendary
}