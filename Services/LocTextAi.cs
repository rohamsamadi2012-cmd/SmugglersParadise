namespace SmugglersParadise.Services;

/// <summary>Persian text for the AI rivals and the Play against AI page.</summary>
internal static class LocTextAi
{
    internal static void Add(Dictionary<string, string> d)
    {
        // Page
        d["SIDE GAME"] = "بازی جانبی";
        d["Face one rival for 8 rounds. Watch how they move, then find the best answer."] =
            "با یک رقیب 8 دور بازی کن. ببین چطور حرکت می‌کند و بهترین جواب را پیدا کن.";
        d["Each rival has a different rule and a different voice. Pick one, play the rounds, and read their rule when the match ends."] =
            "هر رقیب قانون و لحن خودش را دارد. یکی را انتخاب کن، دورها را بازی کن و بعد از مسابقه قانونش را بخوان.";
        d["The match has a known end: 8 rounds. Think about what that does to the last rounds."] =
            "مسابقه پایان معلومی دارد: 8 دور. فکر کن این چه اثری روی دورهای آخر می‌گذارد.";
        d["CHOOSE YOUR RIVAL"] = "رقیبت را انتخاب کن";
        d["Start match"] = "شروع مسابقه";
        d["RIVAL"] = "رقیب";
        d["RIVAL · {0}"] = "رقیب · {0}";
        d["MATCH LOG"] = "گزارش مسابقه";
        d["MATCH OVER"] = "مسابقه تمام شد";
        d["RIVAL'S RULE"] = "قانون رقیب";
        d["Rematch"] = "بازی دوباره";
        d["Choose another rival"] = "رقیب دیگری انتخاب کن";
        d["Match over"] = "مسابقه تمام شد";
        d["Round {0} of {1}"] = "دور {0} از {1}";
        d["You {0}   ·   {1} {2}"] = "تو {0}   ·   {1} {2}";
        d["Round {0}: you went {1}, {2} went {3}."] = "دور {0}: تو {1} رفتی، {2} {3} رفت.";
        d["You {0} · {2} {1}. {3}"] = "تو {0} · {2} {1}. {3}";
        d["See result →"] = "دیدن نتیجه ←";
        d["The match is a draw."] = "مسابقه مساوی شد.";
        d["You won the match."] = "مسابقه را بردی.";
        d["You lost the match."] = "مسابقه را باختی.";
        d["You {0} coins   ·   {1} {2} coins"] = "تو {0} سکه   ·   {1} {2} سکه";

        // Darya
        d["Darya"] = "دریا";
        d["The Mirror with a Grudge"] = "آینهٔ کینه‌کش";
        d["A calm trader who answers kindness with kindness and betrayal with betrayal."] =
            "تاجری آرام که مهربانی را با مهربانی و خیانت را با خیانت جواب می‌دهد.";
        d["Starts fair. Copies your last move. If you cheat her twice in total, she cheats forever."] =
            "منصفانه شروع می‌کند. حرکت آخر تو را کپی می‌کند. اگر در کل دو بار به او تقلب کنی، برای همیشه تقلب می‌کند.";
        d["Fair play keeps her fair. Two cheats close the door for good."] =
            "بازی منصفانه او را منصف نگه می‌دارد. دو تقلب در را برای همیشه می‌بندد.";
        d["Fair trade. I like that."] = "معاملهٔ منصفانه. خوشم می‌آید.";
        d["You cheated me. Now I answer the same way."] = "به من تقلب کردی. حالا همان‌طور جواب می‌دهم.";
        d["You played fair enough. The mirror is kind to you."] = "به‌قدر کافی منصفانه بازی کردی. آینه با تو مهربان است.";
        d["You cheated twice. I never opened the door again."] = "دو بار تقلب کردی. دیگر هرگز در را باز نکردم.";

        // Rostam
        d["Rostam"] = "رستم";
        d["The Forgiving Giant"] = "غول بخشنده";
        d["A giant with a short memory for anger and a long memory for fair deals."] =
            "غولی که خشم را زود فراموش می‌کند و معاملهٔ منصفانه را دیر.";
        d["Starts fair. Cheats back once after each cheat, then returns to fair."] =
            "منصفانه شروع می‌کند. بعد از هر تقلب یک بار تقلب را جواب می‌دهد، بعد به منصفانه برمی‌گردد.";
        d["He gives you a way back. A grudge with an end lets a fair route start again."] =
            "او راه برگشت را باز می‌گذارد. کینه‌ای که تمام می‌شود اجازه می‌دهد مسیر منصفانه دوباره شروع شود.";
        d["Good. Let us keep the coins moving."] = "خوب است. بگذار سکه‌ها در گردش بمانند.";
        d["That was low. I will take one back, then we forget it."] = "این نامردی بود. یکی را پس می‌گیرم، بعد فراموشش می‌کنیم.";
        d["You stayed honest and won. Rostam respects that."] = "صادق ماندی و بردی. رستم به این احترام می‌گذارد.";
        d["You took too much. Rostam does not forget twice."] = "زیادی گرفتی. رستم دو بار فراموش نمی‌کند.";

        // Officer Bahram
        d["Officer Bahram"] = "افسر بهرام";
        d["The Inspector"] = "بازرس";
        d["A port officer who checks your papers before he decides who you are."] =
            "افسر بندری که اول مدارکت را بررسی می‌کند، بعد تصمیم می‌گیرد تو کی هستی.";
        d["Tests you first: fair, cheat, fair, fair. If you cheated in those rounds, he copies you. If not, he cheats you for the rest of the match."] =
            "اول آزمایشت می‌کند: منصفانه، تقلب، منصفانه، منصفانه. اگر در آن دورها تقلب کرده باشی، کپی‌ات می‌کند. اگر نه، بقیهٔ مسابقه به تو تقلب می‌کند.";
        d["He tests first, then settles. Trust him early and he takes the last coins."] =
            "اول آزمایش می‌کند، بعد تصمیم می‌گیرد. اول به او اعتماد کنی، سکه‌های آخر را می‌گیرد.";
        d["Good. My notes say you can be trusted."] = "خوب است. یادداشت‌هایم می‌گویند می‌توان به تو اعتماد کرد.";
        d["I am writing this down."] = "این را یادداشت می‌کنم.";
        d["You played fair in the test. The officer took the rest."] = "در آزمایش منصفانه بازی کردی. افسر بقیه را گرفت.";
        d["You cheated during the test. He only copied you after that."] = "در آزمایش تقلب کردی. او بعد از آن فقط کپی‌ات کرد.";

        // Narges
        d["Narges"] = "نرگس";
        d["The Score Chaser"] = "دنبال‌کنندهٔ امتیاز";
        d["A merchant who watches the coin count, not your face."] = "تاجری که به شمار سکه‌ها نگاه می‌کند، نه به صورت تو.";
        d["Plays fair while she is level or ahead. When she falls behind on coins, she cheats until she is level again."] =
            "تا وقتی مساوی یا جلو باشد منصفانه بازی می‌کند. وقتی در سکه‌ها عقب بیفتد، تا مساوی شدن تقلب می‌کند.";
        d["She only cheats when she is losing. Keep the score close and she stays fair."] =
            "او فقط وقتی بازنده است تقلب می‌کند. امتیاز را نزدیک نگه دار تا منصف بماند.";
        d["Still even. Fair is fine with me."] = "هنوز مساوی است. منصفانه برای من خوب است.";
        d["You are ahead. I want my coins back."] = "تو جلو هستی. سکه‌هایم را می‌خواهم.";
        d["The count says I am ahead. Good match."] = "شمارش می‌گوید جلو هستم. مسابقهٔ خوبی بود.";
        d["You kept the count close. Well played."] = "امتیاز را نزدیک نگه داشتی. خوب بازی کردی.";

        // Magician Kian
        d["Magician Kian"] = "جادوگر کیان";
        d["The Last-Three Trick"] = "ترفند سه تای آخر";
        d["A showman who reads your habits and hides his trick in plain sight."] =
            "نمایشگری که عادت‌هایت را می‌خواند و ترفندش را جلوی چشم پنهان می‌کند.";
        d["Opens fair, fair, cheat. After that, he plays whatever you played most in your last three rounds."] =
            "با منصفانه، منصفانه، تقلب شروع می‌کند. بعد از آن، هر چیزی را که در سه دور آخر بیشتر بازی کرده باشی، بازی می‌کند.";
        d["He copies your habit, not your last move. Mix your moves and he cannot read you."] =
            "او عادتت را کپی می‌کند، نه حرکت آخرت را. حرکت‌هایت را قاطی کن تا نتواند بخواندت.";
        d["Aha. You are hard to read."] = "آها. خواندنت سخت است.";
        d["A new trick? I will remember it."] = "ترفند تازه؟ به خاطر می‌سپارمش.";
        d["I read your pattern. The trick worked."] = "الگویت را خواندم. ترفند کار کرد.";
        d["You mixed your moves. I could not read you."] = "حرکت‌هایت را قاطی کردی. نتوانستم بخوانمت.";

        // Queen Shirin
        d["Queen Shirin"] = "ملکه شیرین";
        d["The Queen of the Final Round"] = "ملکهٔ دور آخر";
        d["A regal host who smiles through dinner and takes the last toast."] =
            "میزبانی شاهانه که در شام لبخند می‌زند و آخرین جام را برمی‌دارد.";
        d["Plays fair every round, except the last two. If you cheat her, she cheats you back the next round."] =
            "هر دور منصفانه بازی می‌کند، جز دو دور آخر. اگر به او تقلب کنی، دور بعد تقلب را جواب می‌دهد.";
        d["She keeps the peace, then takes the end. With a known ending, trust breaks at the close."] =
            "او صلح را نگه می‌دارد، بعد پایان را می‌گیرد. با پایان معلوم، اعتماد در انتها می‌شکند.";
        d["How lovely. Fair trade suits us both."] = "چه دلپذیر. معاملهٔ منصفانه به هر دوی ما می‌آید.";
        d["You tried to trick the queen. I do not forget."] = "خواستی ملکه را گول بزنی. من فراموش نمی‌کنم.";
        d["The queen keeps the last coin."] = "ملکه آخرین سکه را نگه می‌دارد.";
        d["You saw my ending coming. Clever."] = "پایانم را از قبل دیدی. زیرکانه بود.";
    }
}
