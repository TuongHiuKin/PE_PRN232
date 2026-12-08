using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using SCMS.WenAPI.KienTH.Models;

[Route("api/[controller]")]
[ApiController]
public class MemberSubscriptionKienThse193042Controller : ControllerBase
{
    private readonly FitnessCenterKienThse193042dbContext _context;
    public MemberSubscriptionKienThse193042Controller(FitnessCenterKienThse193042dbContext context)
    {
        _context = context;
    }

    // GET: api/MemberSubscriptionKienThse193042
    [HttpGet]
    [EnableQuery]
    public async Task<ActionResult<IEnumerable<MemberSubscriptionKienThse193042>>> GetMemberSubscriptionKienThse193042()
    {
        return await _context.MemberSubscriptionKienThse193042s.ToListAsync();
    }

    // GET: api/MemberSubscriptionKienThse193042/5
    [HttpGet("{membersubscriptionkienthse193042id}")]
    public async Task<ActionResult<MemberSubscriptionKienThse193042>> GetMemberSubscriptionKienThse193042(int membersubscriptionkienthse193042id)
    {
        var membersubscriptionkienthse193042 = await _context.MemberSubscriptionKienThse193042s.FindAsync(membersubscriptionkienthse193042id);

        if (membersubscriptionkienthse193042 == null)
        {
            return NotFound();
        }

        return membersubscriptionkienthse193042;
    }

    // PUT: api/MemberSubscriptionKienThse193042/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{membersubscriptionkienthse193042id}")]
    public async Task<IActionResult> PutMemberSubscriptionKienThse193042(int? membersubscriptionkienthse193042id, MemberSubscriptionKienThse193042 membersubscriptionkienthse193042)
    {
        if (membersubscriptionkienthse193042id != membersubscriptionkienthse193042.MemberSubscriptionKienThse193042id)
        {
            return BadRequest();
        }

        _context.Entry(membersubscriptionkienthse193042).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MemberSubscriptionKienThse193042Exists(membersubscriptionkienthse193042id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/MemberSubscriptionKienThse193042
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<MemberSubscriptionKienThse193042>> PostMemberSubscriptionKienThse193042(MemberSubscriptionKienThse193042 membersubscriptionkienthse193042)
    {
        _context.MemberSubscriptionKienThse193042s.Add(membersubscriptionkienthse193042);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMemberSubscriptionKienThse193042", new { membersubscriptionkienthse193042id = membersubscriptionkienthse193042.MemberSubscriptionKienThse193042id }, membersubscriptionkienthse193042);
    }

    // DELETE: api/MemberSubscriptionKienThse193042/5
    [HttpDelete("{membersubscriptionkienthse193042id}")]
    public async Task<IActionResult> DeleteMemberSubscriptionKienThse193042(int? membersubscriptionkienthse193042id)
    {
        var membersubscriptionkienthse193042 = await _context.MemberSubscriptionKienThse193042s.FindAsync(membersubscriptionkienthse193042id);
        if (membersubscriptionkienthse193042 == null)
        {
            return NotFound();
        }

        _context.MemberSubscriptionKienThse193042s.Remove(membersubscriptionkienthse193042);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MemberSubscriptionKienThse193042Exists(int? membersubscriptionkienthse193042id)
    {
        return _context.MemberSubscriptionKienThse193042s.Any(e => e.MemberSubscriptionKienThse193042id == membersubscriptionkienthse193042id);
    }


    // GET: api/MembershipPackageKienThse193042s
    [HttpGet("MembershipPackageKienThse193042s")]
    public async Task<ActionResult<IEnumerable<MembershipPackageKienThse193042>>> GetMembershipPackageKienThse193042()
    {
        return await _context.MembershipPackageKienThse193042s.ToListAsync();
    }


    [HttpGet("filter/{code}/{amount}")]
    public async Task<ActionResult<IEnumerable<MemberSubscriptionKienThse193042>>> GetMemberSubscriptionKienThse193042(string code, decimal amount)
    {
        return await _context.MemberSubscriptionKienThse193042s
            .Where(t => (string.IsNullOrEmpty(code) || (t.SubscriptionCode != null && t.SubscriptionCode.Contains(code)))
            && (amount == 0 || t.PricePaid == amount)
            
            ).ToListAsync();
    }



    [HttpPost("search")]
    public async Task<ActionResult<IEnumerable<MemberSubscriptionKienThse193042>>> SearchMemberSubscriptionKienThse193042([FromBody] SearchRequest search)
    {
        return await _context.MemberSubscriptionKienThse193042s
            .Where(t => (string.IsNullOrEmpty(search.Code) || t.SubscriptionCode.Contains(search.Code))&& (search.Amount == null || search.Amount == 0 || t.PricePaid == search.Amount)

            ).ToListAsync();
    }

    // GET: api/MemberSubscriptionKienThse193042/filter-by-package/2
    // Filter theo goi tap (dung cho dropdown)
    [HttpGet("filter-by-package/{packageId}")]
    public async Task<ActionResult<IEnumerable<MemberSubscriptionKienThse193042>>> FilterByPackageMemberSubscriptionKienThse193042(int packageId)
    {
        return await _context.MemberSubscriptionKienThse193042s
            .Where(t => packageId == 0 || t.MembershipPackageKienThse193042id == packageId)
            .ToListAsync();
    }
}

public class SearchRequest()
{
    public string? Code { get; set; }

    public decimal? Amount { get; set; }
}
