namespace SmugglersParadise.Services;

/// <summary>Persian text for Job 04, the sandbox, and the evolution presets.</summary>
internal static class LocTextEvolution
{
    internal static void Add(Dictionary<string, string> d)
    {
        d["JOB 04 OF 04"] = "مأموریت 04 از 04";
        d["25 smugglers run the port. Each generation, the weakest crews leave and the strongest are cloned. Change the rules and watch who takes over."] =
            "25 قاچاقچی بندر را می‌گردانند. در هر نسل، ضعیف‌ترین گروه‌ها می‌روند و قوی‌ترین‌ها تکثیر می‌شوند. قوانین را عوض کن و ببین چه کسی کنترل را می‌گیرد.";
        d["One generation has three steps: every pair plays a match, the 5 lowest scorers leave, and the 5 highest scorers are cloned. Then it repeats."] =
            "هر نسل سه قدم دارد: هر جفت یک مسابقه بازی می‌کند، 5 امتیاز کمترین می‌روند و 5 امتیاز بیشترین تکثیر می‌شوند. بعد دوباره تکرار می‌شود.";
        d["A mistake flips a move by accident. A crew that meant to go fair may cheat, and the other crew only sees the cheat."] =
            "اشتباه یک حرکت را تصادفی برعکس می‌کند. گروهی که قصد داشت منصفانه برود ممکن است تقلب کند و گروه دیگر فقط تقلب را می‌بیند.";
        d["CHOOSE THE RULES"] = "قوانین را انتخاب کن";
        d["CUSTOM SANDBOX"] = "جعبهٔ شن اختصاصی";
        d["Starting port"] = "بندر آغازین";
        d["PORT LOG"] = "گزارش بندر";
        d["Next port →"] = "بندر بعد ←";
        d["Run all 12"] = "اجرای همهٔ 12";
        d["Run all {0}"] = "اجرای همهٔ {0}";
        d["RESULT"] = "نتیجه";
        d["The port has spoken"] = "بندر سخن گفت";
        d["Play again with these rules"] = "دوباره با این قوانین بازی کن";
        d["Back to campaign"] = "بازگشت به کمپین";
        d["After generation {0} of {1}"] = "بعد از نسل {0} از {1}";
        d["Best average this generation: {0} ({1} coins per crew)."] = "بهترین میانگین این نسل: {0} ({1} سکه برای هر گروه).";
        d["Cloned: {0}"] = "تکثیرشده: {0}";
        d["Removed: {0}"] = "حذف‌شده: {0}";
        d["Gen {0}: {1}"] = "نسل {0}: {1}";
        d["{0} now runs the whole port."] = "{0} حالا تمام بندر را می‌گرداند.";
        d["{0} runs the whole port."] = "{0} تمام بندر را می‌گرداند.";
        d["{0} takes control with {1} of {2} crews."] = "{0} با {1} از {2} گروه کنترل را می‌گیرد.";
        d["No crew takes over. {0} holds the largest share with {1} of {2} crews."] =
            "هیچ گروهی کنترل را نمی‌گیرد. {0} بیشترین سهم را با {1} از {2} گروه دارد.";
        d["{0} holds {1} of {2} crews and leads the port."] = "{0} با {1} از {2} گروه پیشتاز بندر است.";
        d["{0} leads the tally at {1} coins per crew and grows from {2} to {3} crews."] =
            "{0} با {1} سکه برای هر گروه در صدر است و از {2} به {3} گروه می‌رسد.";
        d["{0} leads the first tally at {1} coins per crew. The weakest {2} crews are replaced."] =
            "{0} در اولین شمارش با {1} سکه برای هر گروه پیشتاز است. {2} گروه ضعیف‌تر جایگزین می‌شوند.";
        d["{0} still leads the tally at {1} coins per crew. The port is still shifting."] =
            "{0} همچنان با {1} سکه برای هر گروه پیشتاز است. بندر هنوز در حال تغییر است.";

        // Sandbox controls
        d["Rounds per match"] = "دور در هر مسابقه";
        d["Both-fair reward"] = "پاداش منصفانهٔ هر دو";
        d["Mistake chance"] = "احتمال اشتباه";
        d["Starting crews"] = "گروه‌های آغازین";
        d["Total crews: {0}"] = "مجموع گروه‌ها: {0}";
        d["{0} rounds"] = "{0} دور";
        d["{0} coins each"] = "{0} سکه برای هر کدام";
        d["{0}%"] = "{0}٪";
        d["Custom rules · {0} rounds · both fair +{1} · {2}% mistakes · {3} crews"] =
            "قوانین اختصاصی · {0} دور · هر دو منصفانه +{1} · {2}٪ اشتباه · {3} گروه";
        d["Add at least one crew to run the port."] = "برای اجرای بندر حداقل یک گروه اضافه کن.";
        d["You changed the rules. Look at who won, then change one rule and run it again."] =
            "قوانین را خودت عوض کردی. ببین چه کسی برد، بعد یک قانون را عوض کن و دوباره اجرا کن.";

        // Presets
        d["Classic"] = "کلاسیک";
        d["10 rounds per match · both fair +2 · 0% mistakes · start: 15 Always Cooperate, 5 Always Cheat, 5 Copycat"] =
            "10 دور در هر مسابقه · هر دو منصفانه +2 · 0٪ اشتباه · شروع: 15 همیشه‌منصف، 5 همیشه‌تقلب، 5 کپی‌کار";
        d["With 10 rounds, a real win-win, and no mistakes, fair reciprocity wins. Copycat is nice, but not naive."] =
            "با 10 دور، برد برد واقعی و بدون اشتباه، عمل متقابل منصفانه برنده می‌شود. کپی‌کار مهربان است، اما ساده‌لوح نه.";
        d["Few meetings"] = "دیدار کم";
        d["1 round per match · both fair +2 · 0% mistakes · start: 23 Always Cooperate, 1 Always Cheat, 1 Copycat"] =
            "1 دور در هر مسابقه · هر دو منصفانه +2 · 0٪ اشتباه · شروع: 23 همیشه‌منصف، 1 همیشه‌تقلب، 1 کپی‌کار";
        d["With only one round per match, cheating pays and trust cannot grow. Fewer repeat interactions mean more distrust."] =
            "با فقط یک دور در هر مسابقه، تقلب سود دارد و اعتماد نمی‌تواند رشد کند. تعامل تکراری کمتر یعنی بی‌اعتمادی بیشتر.";
        d["No win-win"] = "بدون برد برد";
        d["10 rounds per match · both fair +1 · 0% mistakes · start: 23 Always Cooperate, 1 Always Cheat, 1 Copycat"] =
            "10 دور در هر مسابقه · هر دو منصفانه +1 · 0٪ اشتباه · شروع: 23 همیشه‌منصف، 1 همیشه‌تقلب، 1 کپی‌کار";
        d["When going fair together pays only +1, cheating keeps a strong edge. Without a real win-win, trust cannot evolve."] =
            "وقتی منصفانه رفتن با هم فقط +1 می‌دهد، تقلب برتری زیادی دارد. بدون برد برد واقعی، اعتماد تکامل نمی‌یابد.";
        d["A little noise"] = "کمی خطا";
        d["10 rounds · both fair +2 · 5% mistakes · start: 13 Always Cheat, 3 each of Copycat, Copykitten, Simpleton, Random"] =
            "10 دور · هر دو منصفانه +2 · 5٪ اشتباه · شروع: 13 همیشه‌تقلب، از هر کدام 3 کپی‌کار، بچه‌گربه، ساده‌دل، تصادفی";
        d["A little miscommunication rewards forgiveness. Copykitten forgives one bad round, so it can rebuild a fair deal."] =
            "کمی سوءتفاهم، بخشش را پاداش می‌دهد. بچه‌گربه یک دور بد را می‌بخشد، پس می‌تواند معاملهٔ منصفانه را دوباره بسازد.";
        d["Noisy port"] = "بندر پرخطا";
        d["10 rounds per match · both fair +2 · 20% mistakes · start: 23 Always Cooperate, 1 Always Cheat, 1 Copycat"] =
            "10 دور در هر مسابقه · هر دو منصفانه +2 · 20٪ اشتباه · شروع: 23 همیشه‌منصف، 1 همیشه‌تقلب، 1 کپی‌کار";
        d["At 20% mistakes, fair crews often look like cheaters. Trust breaks down. Too much miscommunication breeds distrust."] =
            "با 20٪ اشتباه، گروه‌های منصف اغلب شبیه تقلب‌کننده به نظر می‌رسند. اعتماد فرو می‌ریزد. سوءتفاهم زیاد بی‌اعتمادی می‌سازد.";
    }
}
