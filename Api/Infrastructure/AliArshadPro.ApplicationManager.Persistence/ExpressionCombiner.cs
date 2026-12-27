using System.Linq.Expressions;

namespace AliArshadPro.ApplicationManager.Persistence;

internal static class ExpressionCombiner
{
    public static Expression<Func<T, bool>> Combine<T>(Expression<Func<T, bool>>? expression1, Expression<Func<T, bool>>? expression2)
    {
        if (expression1 == null && expression2 == null)
        {
            return _ => true;
        }

        if (expression1 == null)
        {
            return expression2!;
        }

        if (expression2 == null)
        {
            return expression1!;
        }

        var parameter = Expression.Parameter(typeof(T));

        var leftVisitor = new ReplaceExpressionVisitor(expression1.Parameters[0], parameter);
        var left = leftVisitor.Visit(expression1.Body);

        var rightVisitor = new ReplaceExpressionVisitor(expression2.Parameters[0], parameter);
        var right = rightVisitor.Visit(expression2.Body);

        return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left!, right!), parameter);
    }

    private class ReplaceExpressionVisitor(Expression oldValue, Expression newValue) : ExpressionVisitor
    {
        public override Expression? Visit(Expression? node)
        {
            if (node == oldValue)
            {
                return newValue;
            }

            return base.Visit(node);
        }
    }
}
