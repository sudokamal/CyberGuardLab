import React, { useState } from 'react';
import { ShieldCheck, ShieldAlert, Key, Eye, EyeOff, CheckCircle2, AlertCircle } from 'lucide-react';
import { securityService } from '../services/api';
import type { PasswordAnalysisResponse } from '../services/api';

export const PasswordAnalyzer: React.FC = () => {
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState<PasswordAnalysisResponse | null>(null);
  const [error, setError] = useState<string | null>(null);

  const handleAnalyze = async (val: string) => {
    setPassword(val);
    if (!val) {
      setResult(null);
      return;
    }

    try {
      setLoading(true);
      setError(null);
      const res = await securityService.analyzePassword(val);
      setResult(res);
    } catch (err: any) {
      console.error(err);
      setError('Failed to analyze password. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  const getStrengthColor = (strength: string) => {
    switch (strength) {
      case 'Very Strong':
        return 'bg-emerald-500';
      case 'Strong':
        return 'bg-teal-500';
      case 'Medium':
        return 'bg-amber-500';
      case 'Weak':
        return 'bg-orange-500';
      case 'Very Weak':
      default:
        return 'bg-rose-500';
    }
  };

  const getStrengthTextColor = (strength: string) => {
    switch (strength) {
      case 'Very Strong':
        return 'text-emerald-400';
      case 'Strong':
        return 'text-teal-400';
      case 'Medium':
        return 'text-amber-400';
      case 'Weak':
        return 'text-orange-400';
      case 'Very Weak':
      default:
        return 'text-rose-400';
    }
  };

  return (
    <div className="flex-grow p-8 overflow-y-auto bg-slate-950">
      <div className="max-w-4xl mx-auto space-y-8">
        {/* Page Header */}
        <div className="flex items-center gap-4">
          <div className="bg-indigo-600/10 p-3 rounded-xl border border-indigo-500/20">
            <Key className="w-8 h-8 text-indigo-400" />
          </div>
          <div>
            <h1 className="text-3xl font-extrabold tracking-tight text-white">Password Strength Analyzer</h1>
            <p className="text-slate-400 mt-1">Audit credentials for entropy, length, complexity, and common dictionary attacks.</p>
          </div>
        </div>

        {/* Main Grid */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
          {/* Input Panel */}
          <div className="md:col-span-2 bg-slate-900/60 border border-slate-800/80 rounded-2xl p-6 shadow-xl backdrop-blur-md space-y-6">
            <div className="space-y-2">
              <label className="text-sm font-semibold text-slate-300">Enter Password to Test</label>
              <div className="relative">
                <input
                  type={showPassword ? 'text' : 'password'}
                  value={password}
                  onChange={(e) => handleAnalyze(e.target.value)}
                  placeholder="Type password here..."
                  className="w-full bg-slate-950/80 border border-slate-800 rounded-xl px-4 py-3.5 pr-12 text-white placeholder-slate-600 focus:outline-none focus:border-indigo-500/60 transition-all font-mono"
                />
                <button
                  type="button"
                  onClick={() => setShowPassword(!showPassword)}
                  className="absolute right-4 top-1/2 -translate-y-1/2 text-slate-500 hover:text-slate-300 transition-colors"
                >
                  {showPassword ? <EyeOff className="w-5 h-5" /> : <Eye className="w-5 h-5" />}
                </button>
              </div>
            </div>

            {loading && <p className="text-xs text-indigo-400 animate-pulse">Analyzing strength...</p>}
            {error && <p className="text-xs text-rose-400">{error}</p>}

            {/* Live Metrics breakdown */}
            {result && (
              <div className="space-y-6 pt-4 border-t border-slate-800/50">
                {/* Visual Strength Meter */}
                <div className="space-y-2">
                  <div className="flex justify-between items-center text-sm">
                    <span className="text-slate-400 font-medium">Security Evaluation:</span>
                    <span className={`font-bold ${getStrengthTextColor(result.strength)}`}>
                      {result.strength} (Score: {result.score}/5)
                    </span>
                  </div>
                  <div className="w-full h-2.5 bg-slate-950 rounded-full overflow-hidden border border-slate-800/60">
                    <div 
                      className={`h-full transition-all duration-300 ${getStrengthColor(result.strength)}`}
                      style={{ width: `${(result.score / 5) * 100}%` }}
                    />
                  </div>
                </div>

                {/* Entropy Indicator */}
                <div className="bg-slate-950/60 rounded-xl p-4 border border-slate-800/50 flex justify-between items-center">
                  <div>
                    <h3 className="text-sm font-semibold text-slate-200">Information Entropy</h3>
                    <p className="text-xs text-slate-500 mt-0.5">Calculated metric representing guess complexity in bits.</p>
                  </div>
                  <div className="text-right">
                    <span className="text-2xl font-black text-indigo-400">{result.entropy}</span>
                    <span className="text-[10px] text-slate-500 block">bits</span>
                  </div>
                </div>

                {/* Rule Checklist */}
                <div className="grid grid-cols-2 gap-4">
                  <div className="flex items-center gap-2">
                    <CheckCircle2 className={`w-4.5 h-4.5 ${result.length >= 12 ? 'text-indigo-400' : 'text-slate-600'}`} />
                    <span className="text-xs text-slate-300">Length &ge; 12 ({result.length})</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <CheckCircle2 className={`w-4.5 h-4.5 ${result.hasUppercase ? 'text-indigo-400' : 'text-slate-600'}`} />
                    <span className="text-xs text-slate-300">Uppercase Letter (A-Z)</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <CheckCircle2 className={`w-4.5 h-4.5 ${result.hasLowercase ? 'text-indigo-400' : 'text-slate-600'}`} />
                    <span className="text-xs text-slate-300">Lowercase Letter (a-z)</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <CheckCircle2 className={`w-4.5 h-4.5 ${result.hasDigit ? 'text-indigo-400' : 'text-slate-600'}`} />
                    <span className="text-xs text-slate-300">Digit / Number (0-9)</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <CheckCircle2 className={`w-4.5 h-4.5 ${result.hasSpecialChar ? 'text-indigo-400' : 'text-slate-600'}`} />
                    <span className="text-xs text-slate-300">Special Character (!@#$)</span>
                  </div>
                </div>
              </div>
            )}
          </div>

          {/* Feedback & Recommendations Panel */}
          <div className="space-y-6">
            {result ? (
              <>
                {/* Warnings card */}
                {result.warnings.length > 0 && (
                  <div className="bg-rose-500/10 border border-rose-500/20 rounded-2xl p-5 space-y-3">
                    <div className="flex items-center gap-2.5 text-rose-400">
                      <ShieldAlert className="w-5 h-5" />
                      <h2 className="font-bold text-sm">Security Warnings</h2>
                    </div>
                    <ul className="space-y-2">
                      {result.warnings.map((w, idx) => (
                        <li key={idx} className="flex gap-2 text-xs text-rose-300/90 leading-relaxed">
                          <AlertCircle className="w-4 h-4 shrink-0 mt-0.5" />
                          <span>{w}</span>
                        </li>
                      ))}
                    </ul>
                  </div>
                )}

                {/* Recommendations card */}
                {result.suggestions.length > 0 ? (
                  <div className="bg-indigo-500/10 border border-indigo-500/20 rounded-2xl p-5 space-y-3">
                    <div className="flex items-center gap-2.5 text-indigo-400">
                      <ShieldCheck className="w-5 h-5" />
                      <h2 className="font-bold text-sm">Remediation Guidelines</h2>
                    </div>
                    <ul className="space-y-2">
                      {result.suggestions.map((s, idx) => (
                        <li key={idx} className="flex gap-2 text-xs text-indigo-300/90 leading-relaxed">
                          <span className="font-semibold text-indigo-400 shrink-0">&bull;</span>
                          <span>{s}</span>
                        </li>
                      ))}
                    </ul>
                  </div>
                ) : (
                  <div className="bg-emerald-500/10 border border-emerald-500/20 rounded-2xl p-5 flex flex-col items-center text-center space-y-3">
                    <ShieldCheck className="w-12 h-12 text-emerald-400" />
                    <div>
                      <h3 className="font-bold text-emerald-400 text-sm">Excellent Password</h3>
                      <p className="text-xs text-emerald-300/80 mt-1">This password meets all recommended cybersecurity requirements.</p>
                    </div>
                  </div>
                )}
              </>
            ) : (
              <div className="bg-slate-900/40 border border-slate-800/60 rounded-2xl p-6 text-center text-slate-500 flex flex-col items-center justify-center h-full min-h-[220px]">
                <Key className="w-10 h-10 text-slate-700 mb-3" />
                <p className="text-xs">Type a password on the left to view security strength audit details.</p>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};
