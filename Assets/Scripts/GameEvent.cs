using System;

public static class GameEvents
{
    // Sarı çizgiye (Kör Nokta) girildiğinde ateşlenir. (true = ileri, false = geri)
    public static Action<bool> OnStagePrepEntered; 
    
    // Mor zardan ışınlanma bittiğinde kilitleri açmak için ateşlenir.
    public static Action OnPlayerTeleported;
}