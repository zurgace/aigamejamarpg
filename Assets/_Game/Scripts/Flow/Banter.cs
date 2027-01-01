namespace Game.Flow
{
    public static class Banter
    {
        public static string Format(string line)
        {
            if (string.IsNullOrEmpty(line))
                return line;
            string chosen = RunState.Instance != null ? RunState.Instance.ChosenName : null;
            if (string.IsNullOrEmpty(chosen))
                chosen = "her";
            return line.Replace("{chosen}", chosen);
        }
    }
}
