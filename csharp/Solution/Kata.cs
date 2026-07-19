using System;
using System.Text.RegularExpressions;

public static class Kata
{
  public static string Nerdify(string str)
  {
    if (str == null)
    {
      throw new ArgumentNullException();
    }
    string replace1 = Regex.Replace(str, "a|A", "4");
    string replace2 = Regex.Replace(replace1, "e|E", "3");
    string result = Regex.Replace(replace2, "l", "1");

    return result;
  }
}