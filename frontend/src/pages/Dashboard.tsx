import React, { useState, useEffect } from 'react';
import { 
  ShieldCheck, 
  ShieldAlert, 
  Server, 
  Terminal, 
  Clock, 
  RefreshCw,
  Key,
  Calendar,
  AlertTriangle,
  ArrowRight
} from 'lucide-react';
import { Link } from 'react-router-dom';
import { dashboardService } from '../services/api';
import type { DashboardSummary } from '../services/api';

export const Dashboard: React.FC = () => {
  const [summary, setSummary] = useState<DashboardSummary | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [refreshing, setRefreshing] = useState(false);

  const fetchSummaryData = async (isSilent = false) => {
    if (!isSilent) setLoading(true);
    else setRefreshing(true);
    setError('');

    try {
      const data = await dashboardService.getSummary();
      setSummary(data);
    } catch (err: any) {
      console.error(err);
      setError('Could not retrieve security summaries. Ensure backend is running.');
    } finally {
      setLoading(false);
      setRefreshing(false);
    }
  };

  useEffect(() => {
    fetchSummaryData();
    // Poll summary data every 10 seconds for real-time background scanner job updates
    const interval = setInterval(() => {
      fetchSummaryData(true);
    }, 10000);
    return () => clearInterval(interval);
  }, []);

  if (loading) {
    return (
      <div className="flex-1 flex flex-col items-center justify-center bg-slate-950 text-slate-400">
        <RefreshCw className="w-8 h-8 animate-spin text-indigo-500 mb-4" />
        <p className="text-sm font-medium tracking-wide">Syncing Threat Intelligence...</p>
      </div>
    );
  }

  const stats = summary?.vulnerabilitySeverityStats || { critical: 0, high: 0, medium: 0, low: 0, info: 0 };
  const totalVulns = stats.critical + stats.high + stats.medium + stats.low + stats.info;

  // Calculate score out of 100 (weighted vulnerabilities)
  // Deduct 25 for critical, 15 for high, 8 for medium, 3 for low
  const rawScore = 100 - (stats.critical * 25 + stats.high * 15 + stats.medium * 8 + stats.low * 3);
  const securityScore = Math.max(10, Math.min(100, rawScore));

  const getScoreColor = (score: number) => {
    if (score >= 85) return 'text-emerald-400 stroke-emerald-500';
    if (score >= 65) return 'text-amber-400 stroke-amber-500';
    return 'text-rose-400 stroke-rose-500';
  };

  return (
    <div className="flex-1 bg-slate-950 p-8 overflow-y-auto">
      {/* Upper Action Bar */}
      <div className="flex items-center justify-between mb-8">
        <div>
          <h1 className="text-3xl font-extrabold text-white tracking-tight">Security Orchestration</h1>
          <p className="text-sm text-slate-400 mt-1">Real-time threat status overview of monitored node network assets</p>
        </div>
        <button
          onClick={() => fetchSummaryData(true)}
          disabled={refreshing}
          className="flex items-center gap-2 px-4 py-2 bg-slate-900 border border-slate-800 hover:bg-slate-800 text-slate-300 hover:text-white rounded-lg text-xs font-semibold tracking-wide transition-all cursor-pointer disabled:opacity-50"
        >
          <RefreshCw className={`w-4 h-4 ${refreshing ? 'animate-spin' : ''}`} />
          Refresh Stats
        </button>
      </div>

      {error && (
        <div className="mb-6 p-4 rounded-lg bg-rose-500/10 border border-rose-500/20 text-rose-400 text-xs">
          {error}
        </div>
      )}

      {/* Hero Stats Grid */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
        {/* Total Assets Card */}
        <div className="bg-slate-900/40 backdrop-blur border border-slate-800/80 rounded-xl p-6 flex items-center gap-4 hover:border-slate-700/60 transition-all">
          <div className="bg-indigo-600/10 p-4 rounded-xl border border-indigo-500/20">
            <Server className="w-6 h-6 text-indigo-400" />
          </div>
          <div>
            <p className="text-xs text-slate-400 font-semibold uppercase tracking-wider">Registered Assets</p>
            <h3 className="text-2xl font-black text-white mt-1">{summary?.totalAssets ?? 0}</h3>
          </div>
        </div>

        {/* Total Scans Card */}
        <div className="bg-slate-900/40 backdrop-blur border border-slate-800/80 rounded-xl p-6 flex items-center gap-4 hover:border-slate-700/60 transition-all">
          <div className="bg-blue-600/10 p-4 rounded-xl border border-blue-500/20">
            <Terminal className="w-6 h-6 text-blue-400" />
          </div>
          <div>
            <p className="text-xs text-slate-400 font-semibold uppercase tracking-wider">Audit Pipelines Run</p>
            <h3 className="text-2xl font-black text-white mt-1">{summary?.totalScansCount ?? 0}</h3>
          </div>
        </div>

        {/* Total Vulnerabilities Card */}
        <div className="bg-slate-900/40 backdrop-blur border border-slate-800/80 rounded-xl p-6 flex items-center gap-4 hover:border-slate-700/60 transition-all">
          <div className={`${totalVulns > 0 ? 'bg-rose-600/10 border-rose-500/20' : 'bg-emerald-600/10 border-emerald-500/20'} p-4 rounded-xl border`}>
            {totalVulns > 0 ? (
              <ShieldAlert className="w-6 h-6 text-rose-400" />
            ) : (
              <ShieldCheck className="w-6 h-6 text-emerald-400" />
            )}
          </div>
          <div>
            <p className="text-xs text-slate-400 font-semibold uppercase tracking-wider">Detected Vulnerabilities</p>
            <h3 className={`text-2xl font-black mt-1 ${totalVulns > 0 ? 'text-rose-400' : 'text-emerald-400'}`}>
              {totalVulns}
            </h3>
          </div>
        </div>
      </div>

      {/* Middle Grid - Visualization and Quick Actions */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8 mb-8">
        {/* Security Score Widget */}
        <div className="bg-slate-900/40 backdrop-blur border border-slate-800/80 rounded-2xl p-6 flex flex-col items-center justify-center text-center">
          <h3 className="text-sm font-bold text-slate-300 uppercase tracking-wider self-start mb-4">Overall Security Index</h3>
          
          <div className="relative w-40 h-40 flex items-center justify-center">
            {/* SVG circle meter */}
            <svg className="w-full h-full transform -rotate-90">
              <circle
                cx="80"
                cy="80"
                r="64"
                className="stroke-slate-800/80"
                strokeWidth="10"
                fill="transparent"
              />
              <circle
                cx="80"
                cy="80"
                r="64"
                className={`transition-all duration-1000 ${getScoreColor(securityScore).split(' ')[1]}`}
                strokeWidth="10"
                fill="transparent"
                strokeDasharray={`${2 * Math.PI * 64}`}
                strokeDashoffset={`${2 * Math.PI * 64 * (1 - securityScore / 100)}`}
                strokeLinecap="round"
              />
            </svg>
            <div className="absolute flex flex-col items-center">
              <span className={`text-4xl font-black ${getScoreColor(securityScore).split(' ')[0]}`}>
                {securityScore}
              </span>
              <span className="text-[10px] text-slate-500 font-bold uppercase tracking-wider mt-0.5">Score Index</span>
            </div>
          </div>

          <p className="text-xs text-slate-400 mt-4 max-w-[240px]">
            {securityScore >= 85 
              ? 'Excellent posture. No critical alerts are pending remediation.'
              : securityScore >= 65 
              ? 'Moderate warning. Resolve pending Medium/High vulnerabilities.'
              : 'Critical Action Required. Network nodes are exposed to active threat parameters.'
            }
          </p>
        </div>

        {/* Threat Distribution Matrix */}
        <div className="bg-slate-900/40 backdrop-blur border border-slate-800/80 rounded-2xl p-6 flex flex-col">
          <h3 className="text-sm font-bold text-slate-300 uppercase tracking-wider mb-6">Threat Distribution Matrix</h3>
          
          <div className="space-y-3.5 flex-1 flex flex-col justify-center">
            {/* Critical */}
            <div>
              <div className="flex justify-between text-xs font-semibold mb-1">
                <span className="text-rose-500 flex items-center gap-1.5">
                  <span className="w-2 h-2 rounded-full bg-rose-500 inline-block" />
                  Critical Severity
                </span>
                <span className="text-slate-300 font-bold">{stats.critical}</span>
              </div>
              <div className="w-full bg-slate-950 rounded-full h-1.5 border border-slate-800/40">
                <div 
                  className="bg-rose-500 h-1.5 rounded-full transition-all duration-500" 
                  style={{ width: `${totalVulns > 0 ? (stats.critical / totalVulns) * 100 : 0}%` }}
                />
              </div>
            </div>

            {/* High */}
            <div>
              <div className="flex justify-between text-xs font-semibold mb-1">
                <span className="text-orange-500 flex items-center gap-1.5">
                  <span className="w-2 h-2 rounded-full bg-orange-500 inline-block" />
                  High Severity
                </span>
                <span className="text-slate-300 font-bold">{stats.high}</span>
              </div>
              <div className="w-full bg-slate-950 rounded-full h-1.5 border border-slate-800/40">
                <div 
                  className="bg-orange-500 h-1.5 rounded-full transition-all duration-500" 
                  style={{ width: `${totalVulns > 0 ? (stats.high / totalVulns) * 100 : 0}%` }}
                />
              </div>
            </div>

            {/* Medium */}
            <div>
              <div className="flex justify-between text-xs font-semibold mb-1">
                <span className="text-amber-500 flex items-center gap-1.5">
                  <span className="w-2 h-2 rounded-full bg-amber-500 inline-block" />
                  Medium Severity
                </span>
                <span className="text-slate-300 font-bold">{stats.medium}</span>
              </div>
              <div className="w-full bg-slate-950 rounded-full h-1.5 border border-slate-800/40">
                <div 
                  className="bg-amber-500 h-1.5 rounded-full transition-all duration-500" 
                  style={{ width: `${totalVulns > 0 ? (stats.medium / totalVulns) * 100 : 0}%` }}
                />
              </div>
            </div>

            {/* Low & Info */}
            <div className="grid grid-cols-2 gap-4 pt-1">
              <div className="bg-slate-950/60 border border-slate-900 rounded-lg p-2.5">
                <span className="text-[10px] text-slate-500 uppercase tracking-wider block font-bold">Low threats</span>
                <span className="text-lg font-black text-blue-400 mt-0.5 block">{stats.low}</span>
              </div>
              <div className="bg-slate-950/60 border border-slate-900 rounded-lg p-2.5">
                <span className="text-[10px] text-slate-500 uppercase tracking-wider block font-bold">Info alerts</span>
                <span className="text-lg font-black text-slate-300 mt-0.5 block">{stats.info}</span>
              </div>
            </div>
          </div>
        </div>

        {/* Quick Utilities Panel */}
        <div className="bg-slate-900/40 backdrop-blur border border-slate-800/80 rounded-2xl p-6 flex flex-col justify-between">
          <div>
            <h3 className="text-sm font-bold text-slate-300 uppercase tracking-wider mb-4">Security Quick Utilities</h3>
            <p className="text-xs text-slate-400 leading-relaxed mb-6">Access additional administrative auditing features directly from the security control room.</p>
          </div>

          <div className="space-y-3.5">
            <Link
              to="/password-analyzer"
              className="flex items-center justify-between p-3.5 rounded-xl bg-slate-950 border border-slate-800 hover:border-indigo-500/50 hover:bg-slate-900/40 transition-all text-xs font-semibold text-slate-200 group"
            >
              <div className="flex items-center gap-3">
                <Key className="w-4 h-4 text-indigo-400" />
                <span>Audit Password Strength</span>
              </div>
              <ArrowRight className="w-3.5 h-3.5 text-slate-500 group-hover:text-indigo-400 transition-colors" />
            </Link>

            <Link
              to="/assets"
              className="flex items-center justify-between p-3.5 rounded-xl bg-slate-950 border border-slate-800 hover:border-violet-500/50 hover:bg-slate-900/40 transition-all text-xs font-semibold text-slate-200 group"
            >
              <div className="flex items-center gap-3">
                <Calendar className="w-4 h-4 text-violet-400" />
                <span>Manage Automated Schedules</span>
              </div>
              <ArrowRight className="w-3.5 h-3.5 text-slate-500 group-hover:text-violet-400 transition-colors" />
            </Link>

            <Link
              to="/assets"
              className="flex items-center justify-between p-3.5 rounded-xl bg-slate-950 border border-slate-800 hover:border-blue-500/50 hover:bg-slate-900/40 transition-all text-xs font-semibold text-slate-200 group"
            >
              <div className="flex items-center gap-3">
                <AlertTriangle className="w-4 h-4 text-blue-400" />
                <span>Scan Assets & Upload files</span>
              </div>
              <ArrowRight className="w-3.5 h-3.5 text-slate-500 group-hover:text-blue-400 transition-colors" />
            </Link>
          </div>
        </div>
      </div>

      {/* Bottom Section - Recent Activity */}
      <div className="bg-slate-900/30 border border-slate-800/80 rounded-2xl p-6 shadow-2xl">
        <h3 className="text-sm font-bold text-slate-200 uppercase tracking-wider mb-6">Recent Orchestrator Activity</h3>

        {!summary?.recentJobs || summary.recentJobs.length === 0 ? (
          <div className="text-center py-12 text-slate-500 text-xs">
            No recent orchestrator activity logged. Trigger scans from the Assets tab.
          </div>
        ) : (
          <div className="space-y-4">
            {summary.recentJobs.map((job) => {
              let badgeClass = 'bg-slate-950 text-slate-400 border-slate-800';
              if (job.status === 'Completed') badgeClass = 'bg-emerald-500/10 text-emerald-400 border-emerald-500/20';
              else if (job.status === 'Running') badgeClass = 'bg-indigo-500/10 text-indigo-400 border-indigo-500/20 animate-pulse';
              else if (job.status === 'Failed') badgeClass = 'bg-rose-500/10 text-rose-400 border-rose-500/20';

              return (
                <div 
                  key={job.id} 
                  className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 p-4 rounded-xl bg-slate-950/40 border border-slate-900/80 hover:border-slate-800/80 transition-all duration-150"
                >
                  <div className="flex items-center gap-3">
                    <div className="bg-slate-900 p-2.5 rounded-lg border border-slate-800">
                      <Clock className="w-4 h-4 text-slate-400" />
                    </div>
                    <div>
                      <div className="flex items-center gap-2">
                        <span className="text-xs font-bold text-white">{job.scanType}</span>
                        <span className="text-[10px] text-slate-500 font-medium">#{job.id}</span>
                      </div>
                      <p className="text-xs text-slate-400 mt-0.5">
                        Target: <span className="text-slate-300 font-medium">{job.targetHost}</span> ({job.label})
                      </p>
                      {job.resultsSummary && (
                        <p className="text-[10px] text-indigo-400 mt-1 font-medium">{job.resultsSummary}</p>
                      )}
                    </div>
                  </div>

                  <div className="flex items-center gap-3 self-end sm:self-auto">
                    <span className={`text-[10px] uppercase font-bold tracking-wider px-2.5 py-1 rounded border ${badgeClass}`}>
                      {job.status}
                    </span>
                    <span className="text-[10px] text-slate-500">
                      {new Date(job.createdAt).toLocaleTimeString()}
                    </span>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>
    </div>
  );
};
