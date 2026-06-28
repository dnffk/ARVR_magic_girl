using System;
using System.Text;
using TMPro;
using UnityEngine;

public class TextScore : MonoBehaviour
{
    private readonly char[] CHO =
    {
        '¤¡','¤¢','¤¤','¤§','¤¨','¤©','¤±','¤²','¤³','¤µ',
        '¤¶','¤·','¤¸','¤¹','¤º','¤»','¤¼','¤½','¤¾'
    };

    private readonly char[] JUNG =
    {
        '¤¿','¤À','¤Á','¤Â','¤Ã','¤Ä','¤Å','¤Æ','¤Ç','¤È',
        '¤É','¤Ê','¤Ë','¤Ì','¤Í','¤Î','¤Ï','¤Ð','¤Ñ','¤Ò','¤Ó'
    };

    private readonly char[] JONG =
    {
        '\0','¤¡','¤¢','¤£','¤¤','¤¥','¤¦','¤§','¤©','¤ª',
        '¤«','¤¬','¤­','¤®','¤¯','¤°','¤±','¤²','¤´','¤µ',
        '¤¶','¤·','¤¸','¤º','¤»','¤¼','¤½','¤¾'
    };

    //ÃÖÁ¾ CER °áÁ¤
    public float ScorePercent(string examText, string playerText)
    {
        float cer = cerCalculate(examText, playerText);
        float score = (1f - cer) * 100f;

        //¹®ÀåÀÌ ±æÀÌ¼­ CERÀÌ 1º¸´Ù Å« °æ¿ì Á¡¼ö º¸Á¤
        return Mathf.Clamp(score, 0f, 100f);
    }

    //CER °è»ê
    public float cerCalculate(string examText, string playerText)
    {
        string examQ = NormalizeText(examText);
        string playerA = NormalizeText(playerText);

        if (string.IsNullOrEmpty(examQ))
        {
            if (string.IsNullOrEmpty(playerA))
                return 0f;

            return 1f;
        }

        int distance = transforDistance(examQ, playerA);
        return (float)distance / examQ.Length;
    }

    //ÀÚÀ½¸ðÀ½ ºÐ¸® + °ø¹é,´À³¦Ç¥ Á¦°Å
    public string NormalizeText(string text)
    {
        if (string.IsNullOrEmpty(text))
            return "";

        text = text.Normalize(NormalizationForm.FormKC);

        StringBuilder sb = new StringBuilder();

        foreach (char c in text)
        {
            //°ø¹é Á¦°Å
            if (char.IsWhiteSpace(c))
                continue;

            //¹®ÀåºÎÈ£ Á¦°Å
            if (char.IsPunctuation(c))
                continue;

            AppendJamo(sb, c);
        }

        return sb.ToString();
    }

    //±ÛÀÚµéÀ» ÃÊ¼º,Áß¼º, Á¾¼ºÀ¸·Î ºÐÇØ
    private void AppendJamo(StringBuilder sb, char c)
    {
        //ÇÑ±Û ¿Ï¼ºÇü ¹üÀ§: °¡~ÆR
        if (c >= 0xAC00 && c <= 0xD7A3)
        {
            int code = c - 0xAC00;

            //ÇÑ±Û À¯´ÏÄÚµå ±¸Á¶¸¦ ÀÌ¿ëÇÑ °è»êÀÌ¶ó´Âµ¥..ÆÛ¿ÓÀ½..
            //ÀúµµÀÌÇØ ¸øÇÞ¾î¿ä..¤»¤»
            int choIndex = code / (21 * 28);
            int jungIndex = (code % (21 * 28)) / 28;
            int jongIndex = code % 28;

            AppendPossiblySplit(sb, CHO[choIndex]);
            AppendPossiblySplit(sb, JUNG[jungIndex]);

            //Á¾¼º ¾ø´Â °æ¿ì(Á¾¼º¾øÀ»¼öµµ ÀÖÀ¸´Ï±î)
            if (jongIndex != 0)
            {
                AppendPossiblySplit(sb, JONG[jongIndex]);
            }
        }
        else
        {
            //¼ýÀÚ, ¿µ¾î, ÀÌ¹Ì ºÐÇØµÈ ÀÚ¸ð µîÀº ±×´ë·Î »ç¿ë
            AppendPossiblySplit(sb, c);
        }
    }

    //º¹ÇÕ ÀÚÀ½ ¸ðÀ½ ÂÉ°³±â
    private void AppendPossiblySplit(StringBuilder sb, char c)
    {
        switch (c)
        {
            //º¹ÇÕ ¸ðÀ½
            case '¤È': sb.Append("¤Ç¤¿"); break;
            case '¤É': sb.Append("¤Ç¤À"); break;
            case '¤Ê': sb.Append("¤Ç¤Ó"); break;
            case '¤Í': sb.Append("¤Ì¤Ã"); break;
            case '¤Î': sb.Append("¤Ì¤Ä"); break;
            case '¤Ï': sb.Append("¤Ì¤Ó"); break;
            case '¤Ò': sb.Append("¤Ñ¤Ó"); break;

            //º¹ÇÕ ¹ÞÄ§
            case '¤£': sb.Append("¤¡¤µ"); break;
            case '¤¥': sb.Append("¤¤¤¸"); break;
            case '¤¦': sb.Append("¤¤¤¾"); break;
            case '¤ª': sb.Append("¤©¤¡"); break;
            case '¤«': sb.Append("¤©¤±"); break;
            case '¤¬': sb.Append("¤©¤²"); break;
            case '¤­': sb.Append("¤©¤µ"); break;

            case '¤®': sb.Append("¤©¤¼"); break;
            case '¤¯': sb.Append("¤©¤½"); break;
            case '¤°': sb.Append("¤©¤¾"); break;
            case '¤´': sb.Append("¤²¤µ"); break;

            default:
                sb.Append(c);
                break;
        }
    }

    //Á¦½ÃµÈ ¹®Àå°ú ÀÎ½ÄµÈ ¹®ÀåÀ» °°°Ô ¸¸µé±â À§ÇØ ÇÊ¿äÇÑ ÃÖ¼Ò ¼öÁ¤ È½¼ö ±¸ÇÏ±â
    private int transforDistance(string source, string target)
    {
        //Ä¡È¯, »èÁ¦, »ðÀÔ
        int sourceLength = source.Length;
        int targetLength = target.Length;

        int[] previous = new int[targetLength + 1];
        int[] current = new int[targetLength + 1];

        for (int j = 0; j <= targetLength; j++)
        {
            previous[j] = j;
        }

        for (int i = 1; i <= sourceLength; i++)
        {
            current[0] = i;

            for (int j = 1; j <= targetLength; j++)
            {
                //ºñ±³ÇÏ°í ÀÖ´Â ÀÚÀ½or¸ðÀ½ÀÌ °°À¸¸é 0, ´Ù¸£¸é 1
                int cost = source[i - 1] == target[j - 1] ? 0 : 1;

                //Ä¡È¯, »èÁ¦, »ðÀÔ Áß °¡Àå ÀÛ°Ô ¹Ù²Ü ¼ö ÀÖ´Â ¹æ¾È ¼±ÅÃ
                current[j] = Mathf.Min(
                    Mathf.Min(
                        current[j - 1] + 1,//»ðÀÔ
                        previous[j] + 1//»èÁ¦
                    ),
                    previous[j - 1] + cost//Ä¡È¯
                );
            }
            int[] temp = previous;
            previous = current;
            current = temp;
        }
        return previous[targetLength];
    }
}