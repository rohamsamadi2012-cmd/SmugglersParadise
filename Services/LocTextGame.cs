namespace SmugglersParadise.Services;

/// <summary>Persian text for the campaign, Job 01, Job 02, and Job 03.</summary>
internal static class LocTextGame
{
    internal static void Add(Dictionary<string, string> d)
    {
        // Campaign
        d["THE PORT"] = "بندر";
        d["Choose your next job"] = "مأموریت بعدی‌ات را انتخاب کن";
        d["Each job teaches one part of the Smuggler's Code. Finish a job to unlock the next one."] =
            "هر مأموریت یک بخش از قانون قاچاقچی را یاد می‌دهد. با تمام کردن هر مأموریت، بعدی باز می‌شود.";
        d["{0} of {1} jobs done."] = "{0} از {1} مأموریت انجام شد.";
        d["CAMPAIGN COMPLETE"] = "کمپین کامل شد";
        d["You know the Smuggler's Code. Trust grows with repeat meetings, real win-wins, and clear signals."] =
            "قانون قاچاقچی را یاد گرفتی. اعتماد با دیدارهای تکراری، برد بردهای واقعی و نشانه‌های روشن رشد می‌کند.";
        d["The One-Time Deal"] = "معاملهٔ یک‌باره";
        d["A stranger. One drop. No tomorrow."] = "یک غریبه. یک قرار. بدون فردا.";
        d["ONE-OFF GAME · DOMINANT STRATEGY"] = "بازی یک‌باره · راهبرد غالب";
        d["Start job"] = "شروع مأموریت";
        d["The Regular Route"] = "مسیر همیشگی";
        d["Five contacts. Hidden endings. Your move changes theirs."] = "پنج مخاطب. پایان‌های پنهان. حرکت تو حرکت آن‌ها را عوض می‌کند.";
        d["REPEATED GAME · RECIPROCITY"] = "بازی تکراری · عمل متقابل";
        d["The Smugglers' Tournament"] = "تورنمنت قاچاقچی‌ها";
        d["Five crews. Every pair plays. Bet on the winner."] = "پنج گروه. هر جفت بازی می‌کند. روی برنده شرط ببند.";
        d["ROUND ROBIN · COPYCAT'S EDGE"] = "دوره‌ای · برتری کپی‌کار";
        d["Evolution of the Coast"] = "تکامل ساحل";
        d["Remove the weakest. Clone the strongest. Change the rules."] = "ضعیف‌ترین را حذف کن. قوی‌ترین را تکثیر کن. قوانین را عوض کن.";
        d["EVOLUTION · THREE BARRIERS TO TRUST"] = "تکامل · سه سد راه اعتماد";
        d["Completed"] = "تمام‌شده";
        d["Open"] = "باز";
        d["Locked"] = "قفل";
        d["Play again"] = "دوباره بازی کن";

        // Job 01
        d["JOB 01 OF 04"] = "مأموریت 01 از 04";
        d["A stranger at the dock offers one drop. You will never meet again."] =
            "غریبه‌ای در اسکله یک قرار پیشنهاد می‌دهد. دیگر هرگز او را نمی‌بینی.";
        d["You each hold 1 coin. Put your coin in the shared drop to go fair. Keep it to cheat. The drop pays 3 coins to the other side for every coin inside."] =
            "هر کدام یک سکه دارید. برای منصفانه بازی کردن، سکه را در صندوق مشترک بگذار. برای تقلب، نگهش دار. صندوق برای هر سکه‌ای که داخلش باشد، 3 سکه به طرف مقابل می‌دهد.";
        d["There is only one round. No names. No future. No second chance."] =
            "فقط یک دور است. بدون اسم. بدون آینده. بدون شانس دوم.";
        d["What do you do?"] = "چه می‌کنی؟";
        d["Go fair — put 1 coin in the drop"] = "منصفانه — یک سکه در صندوق بگذار";
        d["Cheat — keep your coin"] = "تقلب — سکه‌ات را نگه دار";
        d["YOU"] = "تو";
        d["THE STRANGER"] = "غریبه";
        d["Next job: The Regular Route →"] = "مأموریت بعدی: مسیر همیشگی ←";
        d["THE ONE-TIME RULE"] = "قانون معاملهٔ یک‌باره";
        d["If the stranger goes fair: cheat gives +3, fair gives +2. If the stranger cheats: cheat gives 0, fair gives -1. Cheating always gives 1 more coin. So the stranger has the same reason to cheat."] =
            "اگر غریبه منصفانه برود: تقلب 3+ می‌دهد، منصفانه 2+. اگر غریبه تقلب کند: تقلب 0 می‌دهد، منصفانه 1-. تقلب همیشه 1 سکه بیشتر می‌دهد. پس غریبه هم همین دلیل را برای تقلب دارد.";
        d["Deal closed."] = "معامله بسته شد.";
        d["You put in 1 coin"] = "یک سکه گذاشتی";
        d["You kept your coin"] = "سکه‌ات را نگه داشتی";
        d["The stranger kept their coin"] = "غریبه سکه‌اش را نگه داشت";
        d["You both kept the coin."] = "هر دو سکه را نگه داشتید.";
        d["You gained 0. The stranger gained 0. You did not lose. In a one-time deal, cheating is the safe choice. The stranger thought the same."] =
            "تو 0 گرفتی. غریبه 0 گرفت. ضرر نکردی. در یک معاملهٔ یک‌باره، تقلب انتخاب امن است. غریبه هم همین فکر را کرد.";
        d["The stranger took the drop."] = "غریبه صندوق را برد.";
        d["You lost 1 coin. The stranger gained 3. Going fair would have paid +2 each only if the stranger also went fair. With no tomorrow, you could not trust them to do that."] =
            "1 سکه از دست دادی. غریبه 3 گرفت. منصفانه رفتن فقط وقتی 2+ برای هر کدام می‌داد که غریبه هم منصفانه برود. بدون فردا، نمی‌توانستی به او اعتماد کنی.";

        // Job 02
        d["JOB 02 OF 04"] = "مأموریت 02 از 04";
        d["Five contacts. Each route lasts 3 to 7 rounds. You will not know the last round until it arrives."] =
            "پنج مخاطب. هر مسیر 3 تا 7 دور طول می‌کشد. تا دور آخر نرسد، نمی‌فهمی آخرین دور است.";
        d["Each round, choose Go fair or Cheat. The contact chooses at the same time. The route can end after any round, so every round may be the one that matters next."] =
            "در هر دور، منصفانه یا تقلب را انتخاب کن. مخاطب هم‌زمان با تو انتخاب می‌کند. مسیر می‌تواند بعد از هر دور تمام شود، پس هر دور شاید دوری باشد که بعدی را عوض می‌کند.";
        d["You meet each contact once. Their name stays hidden until the route ends."] =
            "هر مخاطب را یک بار می‌بینی. نامش تا پایان مسیر پنهان می‌ماند.";
        d["CONTACT 1 OF 5 · UNKNOWN"] = "مخاطب 1 از 5 · ناشناس";
        d["CONTACT {0} OF {1} · UNKNOWN"] = "مخاطب {0} از {1} · ناشناس";
        d["CONTACT {0} OF {1} · {2}"] = "مخاطب {0} از {1} · {2}";
        d["Round 1"] = "دور 1";
        d["Round {0}"] = "دور {0}";
        d["Your coins: {0}   ·   Contact coins: {1}"] = "سکه‌های تو: {0}   ·   سکه‌های مخاطب: {1}";
        d["This contact — you {0} · them {1}"] = "این مخاطب — تو {0} · او {1}";
        d["ROUTE LOG"] = "گزارش مسیر";
        d["CONTACT REVEALED"] = "مخاطب رو شد";
        d["Next round →"] = "دور بعد ←";
        d["Finish the route →"] = "پایان مسیر ←";
        d["Meet the next contact →"] = "دیدار با مخاطب بعدی ←";
        d["ROUTE COMPLETE"] = "مسیر کامل شد";
        d["In a repeated game, the best move depends on what comes next. Copycat starts fair, rewards fair play, and punishes cheating at once. It is nice, but not naive."] =
            "در بازی تکراری، بهترین حرکت به دور بعد بستگی دارد. کپی‌کار منصفانه شروع می‌کند، کار منصفانه را پاداش می‌دهد و تقلب را فوری تنبیه می‌کند. مهربان است، اما ساده‌لوح نه.";
        d["Play the route again"] = "دوباره این مسیر را بازی کن";
        d["Next job: The Smugglers' Tournament →"] = "مأموریت بعدی: تورنمنت قاچاقچی‌ها ←";
        d["Round {0}: you went {1}, they went {2}."] = "دور {0}: تو {1} رفتی، او {2} رفت.";
        d["You won this round."] = "این دور را بردی.";
        d["They won this round."] = "این دور را باختی.";
        d["Both gained this round."] = "هر دو این دور سود کردید.";
        d["Nobody gained this round."] = "هیچ‌کس این دور سودی نکرد.";
        d["You {0} · Contact {1}. {2}"] = "تو {0} · مخاطب {1}. {2}";
        d["Route ended after {0} rounds"] = "مسیر بعد از {0} دور تمام شد";
        d["No rounds yet. The first move is yours."] = "هنوز دوری بازی نشده. حرکت اول مال توست.";
        d["R{0}"] = "د{0}";
        d["You: {0}"] = "تو: {0}";
        d["Them: {0}"] = "او: {0}";
        d["You never cheated, so it stayed fair."] = "تو هرگز تقلب نکردی، پس منصفانه ماند.";
        d["You cheated {0} times, so it cheated you back."] = "{0} بار تقلب کردی، پس او هم به تو تقلب کرد.";
        d["You cheated once, so it cheated you back."] = "یک بار تقلب کردی، پس او هم به تو تقلب کرد.";
        d["It cheated in every round. Each fair move you made lost 1 coin."] =
            "در هر دور تقلب کرد. هر بار که منصفانه رفتی 1 سکه از دست دادی.";
        d["It went fair in every round. You went fair {0} times."] = "در هر دور منصفانه رفت. تو {0} بار منصفانه رفتی.";
        d["It went fair in every round. You went fair once."] = "در هر دور منصفانه رفت. تو یک بار منصفانه رفتی.";
        d["You cheated once, so it never forgave you."] = "یک بار تقلب کردی، پس هرگز نبخشید.";
        d["You never cheated it, so it kept cheating you."] = "هرگز به او تقلب نکردی، پس او همچنان به تو تقلب کرد.";
        d["You cheated it, so it copied you from then on."] = "به او تقلب کردی، پس از آن به بعد کپی‌ات کرد.";
        d["Your total: {0} coins   ·   Contacts: {1} coins"] = "مجموع تو: {0} سکه   ·   مخاطب‌ها: {1} سکه";
        d["Port legend."] = "افسانهٔ بندر.";
        d["You found win-wins and kept them. You played fair with fair contacts and did not let cheaters profit."] =
            "برد بردها را پیدا کردی و نگه داشتی. با مخاطب‌های منصف منصفانه بازی کردی و نگذاشتی تقلب‌کننده‌ها سود کنند.";
        d["Sharp trader."] = "تاجر زیرک.";
        d["You built fair routes and cut off contacts who cheated."] = "مسیرهای منصفانه ساختی و مخاطب‌های تقلب‌کننده را قطع کردی.";
        d["Steady hand."] = "دست استوار.";
        d["You made gains and paid for a few lessons."] = "سود کردی و بابت چند درس هزینه دادی.";
        d["You survived the route."] = "از مسیر جان سالم به در بردی.";
        d["Look at the rounds where you lost coins, and ask what you could change next time."] =
            "به دورهایی نگاه کن که سکه از دست دادی و بپرس دفعهٔ بعد چه چیزی را می‌توانی عوض کنی.";
        d["The route took your coins."] = "مسیر سکه‌هایت را برد.";
        d["Cheating is safe in a one-time deal, but it burns a repeated partner."] =
            "تقلب در معاملهٔ یک‌باره امن است، اما شریک تکراری را می‌سوزاند.";

        // Job 03
        d["JOB 03 OF 04"] = "مأموریت 03 از 04";
        d["Five crews. Each pair plays one 10-round match. Every coin adds to the crew's total. Who will finish first?"] =
            "پنج گروه. هر جفت یک مسابقهٔ 10 دوره بازی می‌کند. هر سکه به مجموع گروه اضافه می‌شود. چه کسی اول می‌شود؟";
        d["Place your bet, then reveal the ten matches one by one. In the round list, F means fair and C means cheat. Each pair is one round: first crew / second crew."] =
            "شرطت را ببند، بعد ده مسابقه را یکی‌یکی رو کن. در فهرست دورها، F یعنی منصفانه و C یعنی تقلب. هر جفت یک دور است: گروه اول / گروه دوم.";
        d["A crew's score is the sum of its coins from all four of its matches."] =
            "امتیاز هر گروه جمع سکه‌هایش از هر چهار مسابقه است.";
        d["PLACE YOUR BET"] = "شرطت را ببند";
        d["Which crew will score the most coins in total?"] = "کدام گروه بیشترین سکه را در کل می‌گیرد؟";
        d["Pick one crew to unlock the tournament."] = "یک گروه انتخاب کن تا تورنمنت باز شود.";
        d["Run tournament"] = "اجرای تورنمنت";
        d["Match 1 of 10"] = "مسابقهٔ 1 از 10";
        d["F = fair · C = cheat · first crew / second crew"] = "F = منصفانه · C = تقلب · گروه اول / گروه دوم";
        d["Reveal match 1 →"] = "نمایش مسابقهٔ 1 ←";
        d["FINAL STANDINGS"] = "جدول نهایی";
        d["Next job: Evolution of the Coast →"] = "مأموریت بعدی: تکامل ساحل ←";
        d["Your bet: {0}. Run the tournament when ready."] = "شرط تو: {0}. هر وقت آماده بودی تورنمنت را اجرا کن.";
        d["Rounds: {0}"] = "دورها: {0}";
        d["{0} vs {1}"] = "{0} در برابر {1}";
        d["Match {0} of {1}"] = "مسابقهٔ {0} از {1}";
        d["Reveal match {0} →"] = "نمایش مسابقهٔ {0} ←";
        d["{0} · {1}W {2}L {3}D"] = "{0} · {1} برد {2} باخت {3} مساوی";
        d["{0} wins the port."] = "{0} بندر را می‌برد.";
        d["You bet on {0}. You called it."] = "روی {0} شرط بستی. درست حدس زدی.";
        d["You bet on {0}. Not this time."] = "روی {0} شرط بستی. این بار نه.";
        d["Copycat is nice, but not naive. It starts fair, rewards fair play, and punishes cheating at once. In a repeated game with the same crews, reciprocity wins."] =
            "کپی‌کار مهربان است، اما ساده‌لوح نه. منصفانه شروع می‌کند، کار منصفانه را پاداش می‌دهد و تقلب را فوری تنبیه می‌کند. در بازی تکراری با همان گروه‌ها، عمل متقابل برنده است.";
    }
}
