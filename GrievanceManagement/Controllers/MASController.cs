using Microsoft.AspNetCore.Mvc;
using ITManagement.Data;
using ITManagement.Models;

namespace ITManagement.Controllers
{
    public class MASController : AdminBaseController
    {
        private readonly AppDbContext _context;

        public MASController(AppDbContext context)
        {
            _context = context;
        }

        // =========================================
        // LIST PAGE (CARD VIEW)
        // =========================================
        public IActionResult MASList()
        {
            var check = CheckAdminAccess();
            if (check != null) return check;

            try
            {
                var items = _context.MASEntry
                    .OrderBy(x => x.ITEM_NAME)
                    .ToList();

                return View(items);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<MASEntry>());
            }
        }

        // =========================================
        // ADD ITEM - GET
        // =========================================
        [HttpGet]
        public IActionResult MASRecord()
        {
            var check = CheckAdminAccess();
            if (check != null) return check;

            return View();
        }

        // =========================================
        // ADD ITEM - POST
        // =========================================
        [HttpPost]
        public IActionResult MASRecord(MASEntry model)
        {
            var check = CheckAdminAccess();
            if (check != null) return check;

            if (!ModelState.IsValid)
                return View(model);

            var counter = _context.MASCounter.FirstOrDefault();

            if (counter == null)
            {
                counter = new MASCounter
                {
                    ID = 1,
                    LAST_NUMBER = 0
                };

                _context.MASCounter.Add(counter);
                _context.SaveChanges();
            }

            counter.LAST_NUMBER++;

            model.ITEM_ID = $"MAS{counter.LAST_NUMBER:D5}";
            if (model.DATE_OF_ENTRY == null)
            {
                model.DATE_OF_ENTRY = DateTime.Now;
            }

            model.CURRENT_QUANTITY = model.TOTAL_QUANTITY;

            _context.MASEntry.Add(model);

            _context.SaveChanges();

            return RedirectToAction("MASList");


        }

        // =========================================
        // DETAILS PAGE
        // =========================================
        public IActionResult MASDetails(string id)
        {
            var check = CheckAdminAccess();
            if (check != null) return check;

            var item = _context.MASEntry
                .FirstOrDefault(x => x.ITEM_ID == id);

            if (item == null)
                return NotFound();

            ViewBag.History = _context.MASTransaction
                .Where(x => x.ITEM_ID == id)
                .OrderByDescending(x => x.DATE_USED)
                .ToList();

            return View(item);
        }

        // =========================================
        // ISSUE ITEM
        // =========================================
        [HttpPost]
        public IActionResult IssueItem(MASTransaction model)
        {
            try
            {
                var item = _context.MASEntry
                    .FirstOrDefault(x => x.ITEM_ID == model.ITEM_ID);

                if (item == null)
                {
                    TempData["Error"] = "Item not found";
                    return RedirectToAction("MASList");
                }

                if (model.USED_QUANTITY <= 0)
                {
                    TempData["Error"] = "Quantity must be greater than zero";
                    return RedirectToAction(
                        "MASDetails",
                        new { id = model.ITEM_ID });
                }

                if (item.CURRENT_QUANTITY <= 0)
                {
                    TempData["Error"] = "No stock available";
                    return RedirectToAction(
                        "MASDetails",
                        new { id = model.ITEM_ID });
                }

                if (model.USED_QUANTITY > item.CURRENT_QUANTITY)
                {
                    TempData["Error"] = "Insufficient stock";
                    return RedirectToAction(
                        "MASDetails",
                        new { id = model.ITEM_ID });
                }

                var counter =
                    _context.MASTransactionCounter
                        .FirstOrDefault();

                if (counter == null)
                {
                    counter = new MASTransactionCounter
                    {
                        ID = 1,
                        LAST_NUMBER = 0
                    };

                    _context.MASTransactionCounter.Add(counter);
                    _context.SaveChanges();
                }

                counter.LAST_NUMBER++;

                model.SYS_ID =
                    $"MTR{counter.LAST_NUMBER:D5}";

                model.DATE_USED = DateTime.Now;

                item.CURRENT_QUANTITY -= model.USED_QUANTITY;

                _context.MASTransaction.Add(model);

                _context.SaveChanges();

                TempData["Success"] =
                    "Item Issued Successfully";

                return RedirectToAction(
                    "MASDetails",
                    new { id = model.ITEM_ID });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "MASDetails",
                    new { id = model.ITEM_ID });
            }
        }

        // =========================================
        // RESTOCK
        // =========================================
        [HttpPost]
        [HttpPost]
        public IActionResult RestockItem(string itemId, int quantity)
        {
            try
            {
                var item = _context.MASEntry
                    .FirstOrDefault(x => x.ITEM_ID == itemId);

                if (item == null)
                {
                    TempData["Error"] = "Item not found";
                    return RedirectToAction("MASList");
                }

                if (quantity <= 0)
                {
                    TempData["Error"] = "Invalid Quantity";
                    return RedirectToAction(
                        "MASDetails",
                        new { id = itemId });
                }

                item.TOTAL_QUANTITY += quantity;
                item.CURRENT_QUANTITY += quantity;

                _context.SaveChanges();

                TempData["Success"] =
                    $"Added {quantity} items to stock";

                return RedirectToAction(
                    "MASDetails",
                    new { id = itemId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "MASDetails",
                    new { id = itemId });
            }
        }
    }
}

