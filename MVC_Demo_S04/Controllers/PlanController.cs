using Microsoft.AspNetCore.Mvc;
using MVC_S3.Repositories.Interfaces;
using MVC_S3.ViewModels;

namespace MVC_S3.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        #region IndexTest
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            var plansViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Name = p.Name,
                IsActive = p.IsActive,
                Price = p.Price
            });

            return View(plansViewModels);
        }
        #endregion

        #region Edit [GET & POST]
        [HttpGet]
        // Plan/Edit/100
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or inactive.";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembership = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.Status == "Active", ct);

            if (hasCurrentMembership)
            {
                TempData["ErrorMessage"] = "Cannot edit a plan that has active memberships.";
                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new UpdatePlanViewModel()
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            updatedPlan.Id = id;

            if (!ModelState.IsValid)
                return View(updatedPlan);

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembership = await _membershipRepository.AnyAsync(
                m => m.PlanId == id && m.Status == "Active", ct);

            if (hasCurrentMembership)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
        }
        #endregion
    }
}