namespace SmugglersParadise.Services;

/// <summary>Persian text for shared UI, the main page, the tutorial, and the strategies.</summary>
internal static class LocTextUi
{
    internal static void Add(Dictionary<string, string> d)
    {
        // Shared UI
        d["← Back"] = "→ بازگشت";
        d["← Back to port"] = "→ بازگشت به بندر";
        d["Read: {0}"] = "درس: {0}";
        d["Fair"] = "منصفانه";
        d["Cheat"] = "تقلب";
        d["fair"] = "منصفانه";
        d["cheat"] = "تقلب";

        // Main page
        d["THEME"] = "پوسته";
        d["LANGUAGE"] = "زبان";
        d["System Default"] = "پیش‌فرض سیستم";
        d["Light"] = "روشن";
        d["Dark"] = "تاریک";
        d["A GAME ABOUT TRUST"] = "بازی‌ای دربارهٔ اعتماد";
        d["Smuggler's Paradise"] = "بهشت قاچاقچی‌ها";
        d["Four jobs in one lawless port. Learn when to go fair, when to cheat, and why trust grows."] =
            "چهار مأموریت در یک بندر بی‌قانون. یاد بگیر کِی منصفانه باشی، کِی تقلب کنی و چرا اعتماد رشد می‌کند.";
        d["BOTH FAIR"] = "هر دو منصفانه";
        d["+2 each"] = "+2 برای هر کدام";
        d["+3 vs -1"] = "+3 در برابر -1";
        d["CHEAT A FAIR DEAL"] = "تقلب در معاملهٔ منصفانه";
        d["BOTH CHEAT"] = "هر دو تقلب";
        d["0 each"] = "0 برای هر کدام";
        d["No jobs completed yet. Your first deal is waiting."] =
            "هنوز هیچ مأموریتی تمام نشده. اولین معامله‌ات در انتظار است.";
        d["Campaign complete. All four jobs are done. Play any job again."] =
            "کمپین کامل شد. هر چهار مأموریت انجام شد. هر مأموریتی را دوباره بازی کن.";
        d["{0} of {1} jobs completed."] = "{0} از {1} مأموریت تمام شد.";
        d["Start Game"] = "شروع بازی";
        d["Play against AI"] = "بازی با هوش مصنوعی";
        d["Game Rules"] = "قوانین بازی";
        d["Inspired by The Evolution of Trust by Nicky Case (ncase.me/trust), which builds on Robert Axelrod's The Evolution of Cooperation. This is a themed adaptation for learning."] =
            "با الهام از بازی The Evolution of Trust اثر نیکی کیس (ncase.me/trust) که بر کتاب The Evolution of Cooperation اثر رابرت اکسلراد بنا شده است. این یک اقتباس موضوعی برای یادگیری است.";

        // Tutorial
        d["FIELD MANUAL"] = "کتابچهٔ میدانی";
        d["The Smuggler's Code"] = "قانون قاچاقچی";
        d["How the game works, and what game theory says about trust."] =
            "بازی چطور کار می‌کند و نظریهٔ بازی دربارهٔ اعتماد چه می‌گوید.";
        d["Back to port"] = "بازگشت به بندر";
        d["1 · One deal"] = "۱ · یک معامله";
        d["You each have 1 coin. Go fair and you put your coin in the shared drop. Cheat and you keep it. If you go fair, the other player receives 3 coins from the drop. If you cheat, you keep your coin and still receive 3 if they went fair."] =
            "هر کدام یک سکه دارید. اگر منصفانه بازی کنی، سکه‌ات را در صندوق مشترک می‌گذاری. اگر تقلب کنی، نگهش می‌داری. اگر منصفانه بازی کنی، بازیکن دیگر از صندوق 3 سکه می‌گیرد. اگر تقلب کنی، سکه‌ات را نگه می‌داری و اگر او منصفانه رفته باشد، باز هم 3 سکه می‌گیری.";
        d["Coins you each gain or lose in one round:"] = "سکه‌هایی که هر کدام در یک دور می‌گیرید یا از دست می‌دهید:";
        d["YOU / THEM"] = "تو / او";
        d["They go fair"] = "او منصفانه";
        d["They cheat"] = "او تقلب";
        d["You go fair"] = "تو منصفانه";
        d["You cheat"] = "تو تقلب";
        d["You +2\nThem +2"] = "تو +2\nاو +2";
        d["You -1\nThem +3"] = "تو -1\nاو +3";
        d["You +3\nThem -1"] = "تو +3\nاو -1";
        d["You 0\nThem 0"] = "تو 0\nاو 0";
        d["In a one-time deal, cheating is the safer move. If they go fair, cheating gives you +3 instead of +2. If they cheat, cheating gives you 0 instead of -1. Cheating scores 1 more coin in both cases. This is the Prisoner's Dilemma: what is best for each player alone leaves both worse off."] =
            "در یک معاملهٔ یک‌باره، تقلب حرکت امن‌تر است. اگر او منصفانه برود، تقلب 3+ به تو می‌دهد به جای 2+. اگر او تقلب کند، تقلب 0 به تو می‌دهد به جای 1-. تقلب در هر دو حالت 1 سکه بیشتر می‌دهد. این همان دوراهی زندانی است: چیزی که برای هر بازیکن به‌تنهایی بهترین است، هر دو را در وضع بدتری می‌گذارد.";
        d["2 · More than once"] = "۲ · بیش از یک بار";
        d["A repeated deal changes the choice. In Job 02 you meet five contacts. Each route lasts 3 to 7 rounds, and you do not know when it will end. What you do now changes what the contact does next."] =
            "معاملهٔ تکراری انتخاب را عوض می‌کند. در مأموریت 02 با پنج مخاطب روبه‌رو می‌شوی. هر مسیر بین 3 تا 7 دور طول می‌کشد و نمی‌دانی کِی تمام می‌شود. کاری که الان می‌کنی، کار بعدی مخاطب را عوض می‌کند.";
        d["1 · REPEAT INTERACTIONS"] = "۱ · تعامل‌های تکرارشونده";
        d["Trust needs a future. The same people must expect to meet again. When the last round is known, everyone has a reason to cheat at the end."] =
            "اعتماد به آینده نیاز دارد. همان آدم‌ها باید انتظار داشته باشند که دوباره همدیگر را ببینند. وقتی دور آخر معلوم است، همه دلیل دارند در پایان تقلب کنند.";
        d["2 · POSSIBLE WIN-WINS"] = "۲ · برد بردهای ممکن";
        d["Both going fair must create value (+2 each), not just move coins from one pocket to another. A game where only one side can gain is a zero-sum game. Trust cannot grow there."] =
            "منصفانه رفتن هر دو باید ارزش بسازد (2+ برای هر کدام)، نه اینکه فقط سکه را از جیبی به جیب دیگر ببرد. بازی‌ای که فقط یک طرف در آن سود می‌کند، بازی صفر است. اعتماد در آن رشد نمی‌کند.";
        d["3 · LOW MISCOMMUNICATION"] = "۳ · سوءتفاهم کم";
        d["Accidents happen. A small chance of a mistake pays to forgive. Too many mistakes make every partner look like a cheater, and trust breaks down."] =
            "اتفاق‌ها می‌افتند. احتمال کمِ اشتباه، بخشش را باارزش می‌کند. اشتباه‌های زیاد هر شریک را شبیه تقلب‌کننده نشان می‌دهند و اعتماد فرو می‌ریزد.";
        d["Copycat sums this up: start fair, then copy the other player's last move. It is nice, but not naive. In the classic tournament, Copycat beats every other crew."] =
            "کپی‌کار این را خلاصه می‌کند: منصفانه شروع کن، بعد حرکت آخر بازیکن دیگر را کپی کن. مهربان است، اما ساده‌لوح نه. در تورنمنت کلاسیک، کپی‌کار همهٔ گروه‌های دیگر را می‌برد.";
        d["3 · Meet the crews"] = "۳ · با گروه‌ها آشنا شو";
        d["Each crew follows one fixed rule. You meet the first five on the Regular Route. All eight can appear in the evolution simulation."] =
            "هر گروه از یک قانون ثابت پیروی می‌کند. پنج تای اول را در مسیر همیشگی می‌بینی. هر هشت گروه می‌توانند در شبیه‌سازی تکامل ظاهر شوند.";
        d["4 · The big lesson"] = "۴ · درس بزرگ";
        d["What the game is, defines what the players do."] = "بازی چیست، بازیکنان همان را انجام می‌دهند.";
        d["Change the number of rounds, the reward for going fair together, or the level of mistakes, and the winning behavior changes. In the short run, the game shapes the players. In the long run, players can shape the game."] =
            "تعداد دورها، پاداش منصفانه رفتن با هم، یا میزان اشتباه‌ها را عوض کن و رفتار برنده عوض می‌شود. در کوتاه‌مدت، بازی بازیکنان را شکل می‌دهد. در بلندمدت، بازیکنان می‌توانند بازی را شکل دهند.";
        d["Build relationships. Find win-wins. Communicate clearly."] = "رابطه بساز. برد برد پیدا کن. روشن حرف بزن.";
        d["Rules and lessons adapted from The Evolution of Trust by Nicky Case (ncase.me/trust), which is based on Robert Axelrod's The Evolution of Cooperation. The original work is dedicated to the public domain."] =
            "قوانین و درس‌ها از The Evolution of Trust اثر نیکی کیس (ncase.me/trust) اقتباس شده‌اند که بر The Evolution of Cooperation اثر رابرت اکسلراد بنا شده است. اثر اصلی به مالکیت عمومی تقدیم شده است.";

        // Strategy catalog
        d["Copycat"] = "کپی‌کار";
        d["The Mirror Runner"] = "دوندهٔ آینه‌ای";
        d["Starts fair. Then copies your last move."] = "منصفانه شروع می‌کند. بعد حرکت آخر تو را کپی می‌کند.";
        d["Nice, but not naive. It rewards fair play and punishes cheating at once."] =
            "مهربان است، اما ساده‌لوح نه. کار منصفانه را پاداش می‌دهد و تقلب را فوری تنبیه می‌کند.";
        d["Always Cheat"] = "همیشه‌تقلب";
        d["The Dockside Pirate"] = "دزد اسکله";
        d["Cheats every round."] = "در هر دور تقلب می‌کند.";
        d["It beats saints and loses to mirrors. With no trust, nobody creates new coins."] =
            "قدیس‌ها را می‌برد و به آینه‌ها می‌بازد. بی‌اعتماد، کسی سکهٔ تازه نمی‌سازد.";
        d["Always Cooperate"] = "همیشه‌منصف";
        d["The True Believer"] = "باورمند راستین";
        d["Goes fair every round."] = "در هر دور منصفانه بازی می‌کند.";
        d["Generous, but easy to exploit. It keeps a fair port alive only while no cheaters appear."] =
            "بخشنده است، اما زود فریب می‌خورد. بندر منصفانه را فقط تا وقتی تقلب‌ها پیدایشان نشده زنده نگه می‌دارد.";
        d["Grudger"] = "کینه‌ورز";
        d["The Old Grudge"] = "کینهٔ کهن";
        d["Starts fair. After one cheat, it cheats forever."] = "منصفانه شروع می‌کند. بعد از یک تقلب، برای همیشه تقلب می‌کند.";
        d["Fair until hurt, then closed for good. One cheat can end a long friendship."] =
            "تا وقتی آسیب نبیند منصف است، بعد برای همیشه بسته می‌شود. یک تقلب می‌تواند دوستی طولانی را تمام کند.";
        d["Detective"] = "کارآگاه";
        d["The Inspector"] = "بازرس";
        d["Opens Fair, Cheat, Fair, Fair. If you ever cheat, it copies you. If you never cheat, it cheats you."] =
            "با منصفانه، تقلب، منصفانه، منصفانه شروع می‌کند. اگر تقلب کنی، کپی‌ات می‌کند. اگر هرگز تقلب نکنی، خودش به تو تقلب می‌کند.";
        d["It tests you first. Cheat it, and it mirrors you. Never cheat it, and it takes advantage."] =
            "اول تو را آزمایش می‌کند. تقلب کنی، آینه‌ات می‌شود. تقلب نکنی، از تو سوءاستفاده می‌کند.";
        d["Copykitten"] = "بچه‌گربه";
        d["The Forgiving Fox"] = "روباه بخشنده";
        d["Starts fair. Cheats back only after you cheat it twice in a row."] =
            "منصفانه شروع می‌کند. فقط اگر دو بار پشت سر هم تقلب کنی، تقلب را جواب می‌دهد.";
        d["It forgives one cheat in a row. When mistakes are common, that mercy helps."] =
            "یک تقلب پشت سر هم را می‌بخشد. وقتی اشتباه‌ها زیاد است، این بخشایش کمک می‌کند.";
        d["Simpleton"] = "ساده‌دل";
        d["The Lucky Drunk"] = "مست خوش‌شانس";
        d["Starts fair. If you went fair, it repeats its last move. If you cheated, it flips its last move."] =
            "منصفانه شروع می‌کند. اگر تو منصفانه رفتی، حرکت آخرش را تکرار می‌کند. اگر تقلب کردی، حرکت آخرش را برعکس می‌کند.";
        d["It repeats a winning move and flips a losing one. Simple, and strong in a messy port."] =
            "حرکت برنده را تکرار و حرکت بازنده را برعکس می‌کند. ساده است و در بندر آشفته قوی.";
        d["Random"] = "تصادفی";
        d["The Dice Thrower"] = "تاس‌انداز";
        d["Goes fair or cheats at random, 50/50."] = "تصادفی منصفانه یا تقلب می‌کند، پنجاه‌پنجاه.";
        d["No plan and no memory. It makes noise, not trust."] = "نه نقشه‌ای دارد نه حافظه‌ای. سروصدا می‌سازد، نه اعتماد.";
    }
}
