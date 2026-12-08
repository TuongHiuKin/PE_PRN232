
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;
using SCMS.WebMVCApp.KienTH.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace SCMS.WebMVCApp.KienTH.Controllers
{
    public class MemberSubscriptionKienThse193042Controller : Controller
    {

        private string WEB_API_URL = string.Empty;

        //public MemberSubscriptionKienThse193042Controller(FitnessCenterKienThse193042dbContext context)
        //{
        //    _context = context;
        //}

        public MemberSubscriptionKienThse193042Controller(IConfiguration configuration) => WEB_API_URL = configuration.GetValue<String>("WebApiUrl");

        //// GET: MEMBERSUBSCRIPTIONKIENTHSE193042S
        //public async Task<IActionResult> Index()    
        //{
        //    return View(await _context.MemberSubscriptionKienThse193042s.ToListAsync());
        //}
        public async Task<IActionResult> Index()
        {
            // Nap dropdown filter goi tap
            await LoadPackageFilter(null);

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042"))
                {           
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    //var memberSubscriptionKienThse193042 = JsonConvert.DeserializeObject<List<MemberSubscriptionKienThse193042>>(apiResponse);
                    var memberSubscriptionKienThse193042 = JsonSerializer.Deserialize<List<MemberSubscriptionKienThse193042>>(apiResponse,
                        new JsonSerializerOptions { 
                            PropertyNameCaseInsensitive = true 
                        });
                    return View(memberSubscriptionKienThse193042);
                }
            }
        }

        // GET: MemberSubscriptionKienThse193042/Filter?packageId=2
        // Filter danh sach theo goi tap (dropdown)
        public async Task<IActionResult> Filter(int? packageId)
        {
            if (packageId == null || packageId == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            // Nap dropdown filter, giu lai goi dang chon
            await LoadPackageFilter(packageId);

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/filter-by-package/" + packageId.ToString()))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var memberSubscriptionKienThse193042 = JsonSerializer.Deserialize<List<MemberSubscriptionKienThse193042>>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    return View("Index", memberSubscriptionKienThse193042);
                }
            }
        }

        // Lay danh sach goi tap tu API de do vao dropdown filter
        private async Task LoadPackageFilter(int? selectedPackageId)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/MembershipPackageKienThse193042s"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var membershipPackageKienThse193042 = JsonSerializer.Deserialize<List<MembershipPackageKienThse193042>>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    ViewData["PackageFilter"] = new SelectList(membershipPackageKienThse193042, "MembershipPackageKienThse193042id", "PackageName", selectedPackageId);
                }
            }
        }


        // GET: MEMBERSUBSCRIPTIONKIENTHSE193042S/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var membersubscriptionkienthse193042 = new MemberSubscriptionKienThse193042();

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/" + id.ToString()))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    //var memberSubscriptionKienThse193042 = JsonConvert.DeserializeObject<List<MemberSubscriptionKienThse193042>>(apiResponse);
                    membersubscriptionkienthse193042 = JsonSerializer.Deserialize<MemberSubscriptionKienThse193042>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    //return View(membersubscriptionkienthse193042);
                }
            }

            //var membersubscriptionkienthse193042 = await _context.MemberSubscriptionKienThse193042s
            //    .FirstOrDefaultAsync(m => m.MemberSubscriptionKienThse193042id == id);
            if (membersubscriptionkienthse193042 == null)
            {
                return NotFound();
            }

            return View(membersubscriptionkienthse193042);
        }

        //GET: MEMBERSUBSCRIPTIONKIENTHSE193042S/Create
        public async Task<IActionResult> Create()
        {
            List<MembershipPackageKienThse193042>? membershipPackageKienThse193042 = null;

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/MembershipPackageKienThse193042s"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    //var memberSubscriptionKienThse193042 = JsonConvert.DeserializeObject<List<MemberSubscriptionKienThse193042>>(apiResponse);
                    membershipPackageKienThse193042 = JsonSerializer.Deserialize<List<MembershipPackageKienThse193042>>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    ViewData["PackageName"] = new SelectList(membershipPackageKienThse193042, "MembershipPackageKienThse193042id", "PackageName");
                }
            }

            var item = new MemberSubscriptionKienThse193042
            {
                SubscriptionCode = "SUB" + DateTime.Now.ToString("yyyyMMddHHmmss"), // mã tự sinh, không trùng
                RegisteredDate = DateTime.Now,
                UpdateAt = DateTime.Now,
                Status = 1,
                IsActive = true,
                MembershipPackageKienThse193042id = membershipPackageKienThse193042?.FirstOrDefault()?.MembershipPackageKienThse193042id

            };

            return View(item);

        }

        // POST: MemberSubscriptionKienThse193042/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberSubscriptionKienThse193042 item)
        {
            if (ModelState.IsValid)
            {
                item.UpdateAt = DateTime.Now;

                using (var httpClient = new HttpClient())
                {
                    // POST = thêm mới
                    using (var response = await httpClient.PostAsJsonAsync(WEB_API_URL + "MemberSubscriptionKienThse193042", item))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            return RedirectToAction(nameof(Index));
                        }

                        string error = await response.Content.ReadAsStringAsync();
                        ModelState.AddModelError("", "Lưu thất bại: " + (int)response.StatusCode + " " + error);
                    }
                }
            }

            // Nạp lại dropdown gói tập (giống GET Create)
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/MembershipPackageKienThse193042s"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var membershipPackageKienThse193042 = JsonSerializer.Deserialize<List<MembershipPackageKienThse193042>>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    ViewData["PackageName"] = new SelectList(membershipPackageKienThse193042, "MembershipPackageKienThse193042id", "PackageName", item.MembershipPackageKienThse193042id);
                }
            }

            return View(item);
        }




        //// POST: MEMBERSUBSCRIPTIONKIENTHSE193042S/Create
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("MemberSubscriptionKienThse193042id,MemberName,PackageType,TrainingGoal,PricePaid,SubscriptionCode,Description,ImageUrl,BenefitInfo,Status,RegisteredDate,UpdateAt,MembershipPackageKienThse193042id,IsActive,MembershipPackageKienThse193042")] MemberSubscriptionKienThse193042 membersubscriptionkienthse193042)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(membersubscriptionkienthse193042);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(membersubscriptionkienthse193042);
        //}

        // GET: MemberSubscriptionKienThse193042/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            MemberSubscriptionKienThse193042? item = null;

            using (var httpClient = new HttpClient())
            {
                // 1) Lấy 1 bản ghi theo id (giống Details)
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/" + id.ToString()))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        return NotFound();
                    }

                    string apiResponse = await response.Content.ReadAsStringAsync();
                    item = JsonSerializer.Deserialize<MemberSubscriptionKienThse193042>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                }
            }

            if (item == null)
            {
                return NotFound();
            }

            // Nạp lại dropdown gói tập (giống GET Create)
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/MembershipPackageKienThse193042s"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var membershipPackageKienThse193042 = JsonSerializer.Deserialize<List<MembershipPackageKienThse193042>>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    ViewData["PackageName"] = new SelectList(membershipPackageKienThse193042, "MembershipPackageKienThse193042id", "PackageName", item.MembershipPackageKienThse193042id);
                }
            }

            return View(item);
        }

        // POST: MemberSubscriptionKienThse193042/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, MemberSubscriptionKienThse193042 item)
        {
            if (id != item.MemberSubscriptionKienThse193042id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                item.UpdateAt = DateTime.Now;

                using (var httpClient = new HttpClient())
                {
                    // PUT = cập nhật (api/MemberSubscriptionKienThse193042/{id})
                    using (var response = await httpClient.PutAsJsonAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/" + id.ToString(), item))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            return RedirectToAction(nameof(Index));
                        }

                        string error = await response.Content.ReadAsStringAsync();
                        ModelState.AddModelError("", "Lưu thất bại: " + (int)response.StatusCode + " " + error);
                    }
                }
            }

            // Nạp lại dropdown gói tập (giống GET Create)
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/MembershipPackageKienThse193042s"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    var membershipPackageKienThse193042 = JsonSerializer.Deserialize<List<MembershipPackageKienThse193042>>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    ViewData["PackageName"] = new SelectList(membershipPackageKienThse193042, "MembershipPackageKienThse193042id", "PackageName", item.MembershipPackageKienThse193042id);
                }
            }

            return View(item);
        }

        //// GET: MEMBERSUBSCRIPTIONKIENTHSE193042S/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var membersubscriptionkienthse193042 = await _context.MemberSubscriptionKienThse193042s
            //    .FirstOrDefaultAsync(m => m.MemberSubscriptionKienThse193042id == id);

            var membersubscriptionkienthse193042 = new MemberSubscriptionKienThse193042();

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/" + id.ToString()))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    //var memberSubscriptionKienThse193042 = JsonConvert.DeserializeObject<List<MemberSubscriptionKienThse193042>>(apiResponse);
                    membersubscriptionkienthse193042 = JsonSerializer.Deserialize<MemberSubscriptionKienThse193042>(apiResponse,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    //return View(membersubscriptionkienthse193042);
                }
            }

            //var membersubscriptionkienthse193042 = await _context.MemberSubscriptionKienThse193042s
            //    .FirstOrDefaultAsync(m => m.MemberSubscriptionKienThse193042id == id);
            if (membersubscriptionkienthse193042 == null)
            {
                return NotFound();
            }

            return View(membersubscriptionkienthse193042);
        }

        //// POST: MEMBERSUBSCRIPTIONKIENTHSE193042S/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.DeleteAsync(WEB_API_URL + "MemberSubscriptionKienThse193042/" + id.ToString()))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                }
            }

            return RedirectToAction(nameof(Index));
        }

        //private bool MemberSubscriptionKienThse193042Exists(int? id)
        //{
        //    return _context.MemberSubscriptionKienThse193042s.Any(e => e.MemberSubscriptionKienThse193042id == id);
        //}
    }
}