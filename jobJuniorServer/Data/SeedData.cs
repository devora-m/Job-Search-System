using jobJuniorServer.Models;

namespace jobJuniorServer.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Categories.Any()) return;

        var dev = new Category {
            CategoryName = "פיתוח",
            SubCategories = new List<SubCategory> {
                new() { SubCategoryName = "פרונטאנד" },
                new() { SubCategoryName = "בקאנד" },
                new() { SubCategoryName = "פול סטאק" },
                new() { SubCategoryName = "מובייל" },
                new() { SubCategoryName = "QA" },
            }
        };
        var design = new Category {
            CategoryName = "עיצוב מוצר",
            SubCategories = new List<SubCategory> {
                new() { SubCategoryName = "UI/UX" },
                new() { SubCategoryName = "Product Design" },
            }
        };
        var data = new Category {
            CategoryName = "דאטה ו-AI",
            SubCategories = new List<SubCategory> {
                new() { SubCategoryName = "אנליזת דאטה" },
                new() { SubCategoryName = "Data Science" },
                new() { SubCategoryName = "Machine Learning" },
            }
        };
        var devops = new Category {
            CategoryName = "DevOps וענן",
            SubCategories = new List<SubCategory> {
                new() { SubCategoryName = "DevOps" },
                new() { SubCategoryName = "Cloud" },
            }
        };
        var cyber = new Category {
            CategoryName = "סייבר",
            SubCategories = new List<SubCategory> {
                new() { SubCategoryName = "אבטחת מידע" },
                new() { SubCategoryName = "Penetration Testing" },
            }
        };
        var product = new Category {
            CategoryName = "ניהול מוצר",
            SubCategories = new List<SubCategory> {
                new() { SubCategoryName = "Product Manager" },
                new() { SubCategoryName = "Product Analyst" },
            }
        };

        context.Categories.AddRange(dev, design, data, devops, cyber, product);
        context.SaveChanges();

        var wix       = new Employer { Name = "Wix",        Email = "hr@wix.com",       Password = "wix123"       };
        var monday    = new Employer { Name = "Monday.com", Email = "hr@monday.com",    Password = "monday123"    };
        var fiverr    = new Employer { Name = "Fiverr",     Email = "hr@fiverr.com",    Password = "fiverr123"    };
        var amdocs    = new Employer { Name = "Amdocs",     Email = "hr@amdocs.com",    Password = "amdocs123"    };
        var elementor = new Employer { Name = "Elementor",  Email = "hr@elementor.com", Password = "elementor123" };
        var taboola   = new Employer { Name = "Taboola",    Email = "hr@taboola.com",   Password = "taboola123"   };

        context.Employers.AddRange(wix, monday, fiverr, amdocs, elementor, taboola);
        context.SaveChanges();

        SubCategory Sub(string name) =>
            context.SubCategories.First(s => s.SubCategoryName == name);

        var jobs = new List<Job>
        {
            new() { Employer = wix, Title = "מפתח פרונטאנד ג'וניור",
                Description = "מחפשים מפתח פרונטאנד ג'וניור להצטרף לצוות המוצר של Wix.",
                AdditionalDescription = "היכרות עם React או Angular. ללא ניסיון נדרש — רק רצון ללמוד.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-5),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("פרונטאנד") } } },

            new() { Employer = monday, Title = "מפתח בקאנד ג'וניור",
                Description = "הצטרפו לצוות הפיתוח של Monday.com ועבדו על מוצרים בסקייל עולמי.",
                AdditionalDescription = "ידע בסיסי ב-Node.js או C#. פרויקט גמר / בוטקאמפ יחשב.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-3),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("בקאנד") } } },

            new() { Employer = wix, Title = "מפתח פול סטאק ג'וניור",
                Description = "עבדו על פיצ'רים end-to-end ב-Wix עם צוותים גלובליים.",
                AdditionalDescription = "ידע בסיסי ב-React + Node.js. בוגרי בוטקאמפ מוזמנים.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-4),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("פול סטאק") } } },

            new() { Employer = elementor, Title = "מפתח מובייל ג'וניור",
                Description = "פיתוח אפליקציית מובייל ל-iOS ו-Android עם React Native.",
                AdditionalDescription = "ידע בסיסי ב-JavaScript. פרויקט מובייל עצמאי יחשב.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-9),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("מובייל") } } },

            new() { Employer = amdocs, Title = "QA ג'וניור",
                Description = "הצטרפו לצוות ה-QA ועבדו על מוצרי תקשורת גלובליים.",
                AdditionalDescription = "קורס QA מוכר כניסיון. חשוב סדר וקפדנות לפרטים.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-2),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("QA") } } },

            new() { Employer = fiverr, Title = "מעצב UI/UX ג'וניור",
                Description = "מחפשים מעצב UI/UX עם עין לפרטים ותשוקה לחוויית משתמש.",
                AdditionalDescription = "ידע ב-Figma. תיק עבודות יחשב יותר מניסיון תעסוקתי.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-7),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("UI/UX") } } },

            new() { Employer = monday, Title = "Product Designer ג'וניור",
                Description = "עיצוב חוויות מוצר ב-Monday.com — מ-wireframe ועד prototype.",
                AdditionalDescription = "ידע ב-Figma. קורס UX / תיק עבודות מספיק.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-6),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("Product Design") } } },

            new() { Employer = fiverr, Title = "אנליסט דאטה ג'וניור",
                Description = "עבודה עם נתוני משתמשים, דשבורדים ובניית תובנות עסקיות.",
                AdditionalDescription = "ידע בסיסי ב-SQL ו-Excel. קורס דאטה / BI נחשב.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-8),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("אנליזת דאטה") } } },

            new() { Employer = taboola, Title = "Data Scientist ג'וניור",
                Description = "עבודה על מודלים לניבוי התנהגות משתמשים ב-Taboola.",
                AdditionalDescription = "ידע ב-Python ו-Pandas. פרויקט גמר בדאטה יחשב.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-11),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("Data Science") } } },

            new() { Employer = amdocs, Title = "מהנדס DevOps ג'וניור",
                Description = "עבודה על pipelines, containers ו-CI/CD בסביבות ייצור.",
                AdditionalDescription = "היכרות עם Docker / Linux. קורס DevOps יחשב.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-12),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("DevOps") } } },

            new() { Employer = elementor, Title = "Cloud Engineer ג'וניור",
                Description = "תמיכה בתשתיות ענן ב-AWS / Azure.",
                AdditionalDescription = "היכרות בסיסית עם AWS. הסמכת Cloud תחשב כניסיון.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-13),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("Cloud") } } },

            new() { Employer = taboola, Title = "חוקר סייבר ג'וניור",
                Description = "זיהוי חולשות ואיומים על מערכות Taboola.",
                AdditionalDescription = "לימודי סייבר / CTF competitions יחשבו. לא נדרש ניסיון תעסוקתי.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-14),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("אבטחת מידע") } } },

            new() { Employer = monday, Title = "Product Manager ג'וניור",
                Description = "סיוע בהגדרת רואדמאפ מוצר, כתיבת PRDs ועבודה עם צוותי פיתוח.",
                AdditionalDescription = "חשיבה אנליטית ותקשורת טובה. רקע טכנולוגי יתרון.",
                Status = JobStatus.Active, UploadDate = DateTime.UtcNow.AddDays(-15),
                JobCategories = new List<JobCategory> { new() { SubCategory = Sub("Product Manager") } } },
        };

        context.Jobs.AddRange(jobs);
        context.SaveChanges();
    }
}