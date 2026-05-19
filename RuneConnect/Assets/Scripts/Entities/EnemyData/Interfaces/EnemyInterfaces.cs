public interface IMovementStrategy
{
    void ExecuteMovement(Enemy enemy);
}

public interface IAttackStrategy
{
    void ExecuteAttack(Enemy enemy);
}