using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Domain.Rules
{
    public class PnLRules
    {
        public static bool IsExcluded(int pnlAmount) => pnlAmount == 0;
    }
}
