import React, { useState, useEffect } from 'react';
import { 
  History, 
  Download, 
  Terminal, 
  CheckCircle, 
  XCircle, 
  Loader2, 
  FileText, 
  ArrowRight
} from 'lucide-react';
import { scanJobService, reportService } from '../services/api';
import type { ScanJob, ScanResult } from '../services/api';

export const Scans: React.FC = () => {
  const [jobs, setJobs] = useState<ScanJob[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  
  // Selected Scan Detail Panel State
  const [selectedJob, setSelectedJob] = useState<ScanJob | null>(null);
  const [results, setResults] = useState<ScanResult[]>([]);
  const [resultsLoading, setResultsLoading] = useState(false);
  const [downloadLoading, setDownloadLoading] = useState(false);

  const fetchJobs = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await scanJobService.getAll();
      // Sort newest jobs first
      setJobs(data.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()));
    } catch (err: any) {
      console.error(err);
      setError('Could not fetch scan history database.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchJobs();
  }, []);

  const handleSelectJob = async (job: ScanJob) => {
    setSelectedJob(job);
    setResults([]);
    setResultsLoading(true);
    try {
      const data = await scanJobService.getResults(job.id);
      setResults(data);
    } catch (err) {
      console.error(err);
    } finally {
      setResultsLoading(false);
    }
  };

  const handleDownloadReport = async (jobId: number) => {
    setDownloadLoading(true);
    try {
      const downloadUrl = await reportService.getPdfDownloadUrl(jobId);
      const link = document.createElement('a');
      link.href = downloadUrl;
      link.setAttribute('download', `CyberGuardReport_${jobId}.pdf`);
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
    } catch (err) {
      console.error(err);
      alert('Could not export PDF report file.');
    } finally {
      setDownloadLoading(false);
    }
  };

  return (
    <div className="flex-1 bg-slate-950 flex overflow-hidden">
      {/* Left List Pane */}
      <div className="w-1/2 border-r border-slate-800/80 p-8 overflow-y-auto flex flex-col h-full">
        <div className="flex items-center justify-between mb-8">
          <div>
            <h1 className="text-3xl font-extrabold text-white tracking-tight">Audit History</h1>
            <p className="text-sm text-slate-400 mt-1">Review execution logs of cybersecurity auditing modules</p>
          </div>
          <button
            onClick={fetchJobs}
            className="p-2 text-slate-400 hover:text-white rounded-lg bg-slate-900 border border-slate-800 hover:bg-slate-800 transition-all cursor-pointer"
          >
            <History className="w-4.5 h-4.5" />
          </button>
        </div>

        {error && (
          <div className="mb-6 p-4 rounded-lg bg-rose-500/10 border border-rose-500/20 text-rose-400 text-xs">
            {error}
          </div>
        )}

        {loading ? (
          <div className="flex-1 flex flex-col items-center justify-center text-slate-500">
            <Loader2 className="w-8 h-8 animate-spin text-indigo-500 mb-4" />
            <p className="text-xs">Accessing scan logs...</p>
          </div>
        ) : jobs.length === 0 ? (
          <div className="flex-1 flex items-center justify-center text-slate-500 text-sm">
            No audits logged yet.
          </div>
        ) : (
          <div className="space-y-3">
            {jobs.map((job) => {
              const isSelected = selectedJob?.id === job.id;
              
              let statusIcon = <Terminal className="w-4 h-4 text-indigo-400" />;
              let statusBorder = 'border-slate-800/80';
              if (job.status === 'Completed') {
                statusIcon = <CheckCircle className="w-4 h-4 text-emerald-400" />;
                statusBorder = isSelected ? 'border-indigo-500' : 'border-slate-800/80';
              } else if (job.status === 'Running') {
                statusIcon = <Loader2 className="w-4 h-4 text-indigo-400 animate-spin" />;
                statusBorder = 'border-indigo-500/50';
              } else if (job.status === 'Failed') {
                statusIcon = <XCircle className="w-4 h-4 text-rose-400" />;
                statusBorder = 'border-rose-500/25';
              }

              return (
                <div
                  key={job.id}
                  onClick={() => handleSelectJob(job)}
                  className={`p-4 rounded-xl bg-slate-900/30 border cursor-pointer transition-all duration-150 ${statusBorder} ${
                    isSelected ? 'bg-indigo-600/10 border-indigo-500 shadow-lg shadow-indigo-500/5' : 'hover:border-slate-700/80'
                  }`}
                >
                  <div className="flex items-center justify-between">
                    <div className="flex items-center gap-3">
                      <div className="bg-slate-900 p-2.5 rounded-lg border border-slate-800">
                        {statusIcon}
                      </div>
                      <div>
                        <div className="flex items-center gap-2">
                          <span className="text-xs font-bold text-white">{job.scanType}</span>
                          <span className="text-[10px] text-slate-500">#{job.id}</span>
                        </div>
                        <p className="text-[11px] text-slate-400 mt-0.5">
                          Target Host ID: {job.assetId}
                        </p>
                      </div>
                    </div>

                    <div className="text-right">
                      <span className={`text-[9px] uppercase font-bold tracking-wider px-2 py-0.5 rounded border ${
                        job.status === 'Completed' 
                          ? 'bg-emerald-500/10 text-emerald-400 border-emerald-500/20' 
                          : job.status === 'Running' 
                          ? 'bg-indigo-500/10 text-indigo-400 border-indigo-500/20 animate-pulse' 
                          : job.status === 'Failed' 
                          ? 'bg-rose-500/10 text-rose-400 border-rose-500/20' 
                          : 'bg-slate-950 text-slate-400'
                      }`}>
                        {job.status}
                      </span>
                      <p className="text-[9px] text-slate-500 mt-1">
                        {new Date(job.createdAt).toLocaleTimeString()}
                      </p>
                    </div>
                  </div>
                  {job.resultsSummary && (
                    <div className="mt-3 pt-3 border-t border-slate-800/60 flex items-center justify-between">
                      <p className="text-[10px] text-slate-400 italic truncate max-w-[85%]">{job.resultsSummary}</p>
                      <ArrowRight className="w-3.5 h-3.5 text-slate-500" />
                    </div>
                  )}
                </div>
              );
            })}
          </div>
        )}
      </div>

      {/* Right Detail Pane */}
      <div className="w-1/2 bg-slate-900/10 p-8 overflow-y-auto h-full flex flex-col">
        {selectedJob ? (
          <div className="flex-1 flex flex-col h-full">
            {/* Header Details */}
            <div className="flex items-center justify-between pb-6 border-b border-slate-800 mb-6">
              <div>
                <div className="flex items-center gap-2">
                  <h2 className="text-xl font-extrabold text-white">{selectedJob.scanType}</h2>
                  <span className="text-xs text-slate-500">#{selectedJob.id}</span>
                </div>
                <p className="text-xs text-slate-400 mt-1">
                  Scheduled: {new Date(selectedJob.createdAt).toLocaleString()}
                </p>
              </div>

              {selectedJob.status === 'Completed' && (
                <button
                  onClick={() => handleDownloadReport(selectedJob.id)}
                  disabled={downloadLoading}
                  className="flex items-center gap-1.5 px-3 py-1.5 bg-emerald-600 hover:bg-emerald-500 text-white rounded-lg text-xs font-semibold tracking-wide transition-all cursor-pointer disabled:opacity-55"
                >
                  {downloadLoading ? (
                    <Loader2 className="w-3.5 h-3.5 animate-spin" />
                  ) : (
                    <Download className="w-3.5 h-3.5" />
                  )}
                  Export PDF
                </button>
              )}
            </div>

            {/* Findings Content */}
            <div className="flex-1 overflow-y-auto space-y-4">
              {resultsLoading ? (
                <div className="flex flex-col items-center justify-center py-20 text-slate-500">
                  <Loader2 className="w-8 h-8 animate-spin text-indigo-500 mb-4" />
                  <p className="text-xs">Decrypting assessment nodes...</p>
                </div>
              ) : results.length === 0 ? (
                <div className="p-8 bg-slate-900/30 border border-slate-800/80 rounded-xl text-center text-slate-500 text-xs">
                  No vulnerabilities or data findings recorded for this audit.
                </div>
              ) : (
                results.map((res) => {
                  let severityBadge = 'bg-slate-950 text-slate-400 border-slate-800';
                  if (res.severity === 'Critical') severityBadge = 'bg-rose-500/10 text-rose-400 border-rose-500/20';
                  else if (res.severity === 'High') severityBadge = 'bg-orange-500/10 text-orange-400 border-orange-500/20';
                  else if (res.severity === 'Medium') severityBadge = 'bg-amber-500/10 text-amber-400 border-amber-500/20';
                  else if (res.severity === 'Low') severityBadge = 'bg-blue-500/10 text-blue-400 border-blue-500/20';

                  // Parse JSON details nicely
                  let prettyJson = '';
                  try {
                    prettyJson = JSON.stringify(JSON.parse(res.detailsJson), null, 2);
                  } catch {
                    prettyJson = res.detailsJson;
                  }

                  return (
                    <div key={res.id} className="bg-slate-900/40 border border-slate-800/80 rounded-xl p-5 space-y-3">
                      <div className="flex items-center justify-between">
                        <h4 className="font-bold text-sm text-white">{res.title}</h4>
                        <span className={`text-[9px] uppercase font-bold tracking-wider px-2 py-0.5 rounded border ${severityBadge}`}>
                          {res.severity}
                        </span>
                      </div>

                      <div className="bg-slate-950 border border-slate-900 rounded-lg p-4 overflow-x-auto">
                        <pre className="text-xs text-indigo-300 font-mono leading-relaxed whitespace-pre-wrap">
                          {prettyJson}
                        </pre>
                      </div>
                    </div>
                  );
                })
              )}
            </div>
          </div>
        ) : (
          <div className="flex-1 flex flex-col items-center justify-center text-slate-500 text-center">
            <FileText className="w-12 h-12 text-slate-700 mb-3" />
            <h3 className="font-semibold text-slate-400 text-sm">Detailed Scan Log</h3>
            <p className="text-xs max-w-xs mt-1">Select an audit pipeline from the history pane to reveal detected vulnerabilities and findings.</p>
          </div>
        )}
      </div>
    </div>
  );
};
