using System;
using System.Collections.Generic;

namespace MyLearningApp
{
    public static class GlobalData
    {
        // 1. STATUS CHAPTER
        public static bool IsChapter1Read = false;
        public static bool IsChapter2Read = false;
        public static bool IsChapter3Read = false;
        public static bool IsChapter4Read = false;

        // 2. DATA DASHBOARD
        public static int FinishedAssignmentCount = 2;
        public static int FinishedQuizCount = 1;
        public static int TotalCourse = 4;

        // 3. STATUS TUGAS & KUIS
        public static bool IsHciAssignmentDone = false;
        public static bool IsEcommerceQuizDone = false;

        // --- STATUS KOMENTAR (UPDATE) ---
        public static bool IsHciCommentSent = false;
        public static string SavedHciComment = "";
        public static string SavedHciCommentDate = ""; // <-- BARU: Simpan Waktu

        // 4. BRANKAS NILAI KUIS
        public static int SavedScoreEcommerce = 0;
        public static List<ResultItemModel> SavedResultsEcommerce = new List<ResultItemModel>();

        // 5. FUNGSI PERSENTASE
        public static double GetDiscretePercentage()
        {
            int selesai = 0;
            if (IsChapter1Read) selesai++;
            if (IsChapter2Read) selesai++;
            if (IsChapter3Read) selesai++;
            if (IsChapter4Read) selesai++;
            return ((double)selesai / 4.0) * 100;
        }
    }

    public class ResultItemModel
    {
        public int No { get; set; }
        public string Question { get; set; }
        public int UserAnswerIndex { get; set; }
        public bool IsCorrect { get; set; }
        public string RealAnswerText { get; set; }

        public string StatusColor => IsCorrect ? "#10B981" : "#EF4444";
        public string StatusText => IsCorrect ? "Correct" : "Wrong";
        public string AnswerText
        {
            get
            {
                if (UserAnswerIndex == -1) return "Skipped";
                return ((char)('A' + UserAnswerIndex)).ToString();
            }
        }
    }
}