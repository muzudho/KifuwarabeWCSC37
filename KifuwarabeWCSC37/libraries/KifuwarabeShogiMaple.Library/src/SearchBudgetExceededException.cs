namespace KifuwarabeShogiMaple.Library;

/// <summary>ライブラリー内部の思考時間切れ。自作部品の失敗と区別します。</summary>
internal sealed class SearchBudgetExceededException(string message) : TimeoutException(message);
